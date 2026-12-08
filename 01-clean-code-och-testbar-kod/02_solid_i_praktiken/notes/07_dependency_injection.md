# Lektion 7: Dependency injection, eller vem sätter ihop allt?

På förmiddagen fick `BookingService` sina beroenden i konstruktorn. Det är **dependency injection** (DI): klassen skapar inte själv det den behöver, den får det utifrån. Men någon måste fortfarande skriva `new`. Frågan är bara var.

DIP och DI låter likadant men är olika saker:

| | Vad | Nivå |
|---|---|---|
| **DIP** | Bero på abstraktioner, inte detaljer | En designprincip |
| **DI** | Ge en klass dess beroenden utifrån | En teknik |
| **DI-container** | Ett bibliotek som skapar objekten åt dig | Ett verktyg |

Man kan följa DIP utan container. Man kan använda en container och ändå bryta mot DIP. Ni har sett båda på LIA.

## Composition root

Någonstans måste allt sättas ihop. Det stället kallas **composition root**, och det ska finnas på *ett* ställe, så nära programmets start som möjligt. I en ASP.NET-app är det `Program.cs`. För hand ser det ut så här:

```csharp
var calculator = new PriceCalculator([new WeeklyDiscountRule(), new RegularCustomerDiscountRule(), new ChildDiscountRule()]);
var repository = new InMemoryBookingRepository();
var service = new BookingService(calculator, repository, new ConsoleReceiptPrinter());
```

Det här är helt okej för ett litet program. Det kallas ibland "pure DI". Ingen magi, och kompilatorn säger till om något saknas.

## Containern i .NET

När grafen växer blir handskriven ihopsättning jobbig. .NET har en inbyggd container i `Microsoft.Extensions.DependencyInjection`, samma som ASP.NET använder. Så här ser Fjällstugan ut registrerad:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Ordningen på reglerna är affärslogik. Den står här, synligt, inte i registreringsordningen.
services.AddSingleton(_ => new PriceCalculator(
    [new WeeklyDiscountRule(), new RegularCustomerDiscountRule(), new ChildDiscountRule()]));
services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();
services.AddTransient<IReceiptPrinter, ConsoleReceiptPrinter>();
services.AddScoped<BookingService>();

using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});

using var scope = provider.CreateScope();
var service = scope.ServiceProvider.GetRequiredService<BookingService>();
service.Book("Kalle", new BookingRequest(RoomType.Family, DateTime.Parse("2026-12-07"), 3, false, Children: 2));
```

Lägg märke till reglerna. Containern *kan* ge `PriceCalculator` alla registrerade `IPriceRule` som en `IEnumerable<IPriceRule>`, i den ordning de registrerades. Men då gömmer man affärslogik, ordningen, i något som ser ut som konfiguration. En kollega som sorterar registreringarna i bokstavsordning "för att det ser snyggare ut" ändrar priserna. Låter det bekant? Det är vecka 1:s 15 kronor igen, i ny förklädnad.

## Livstider

Varje registrering har en livstid. Det är här de flesta DI-buggar i produktion uppstår.

| Livstid | En instans per … | Passar för |
|---|---|---|
| `Singleton` | hela programmet | Tillståndslöst, eller delat med avsikt (cache, konfiguration) |
| `Scoped` | scope (i ASP.NET: en HTTP-request) | Det som hör till en användares anrop, t.ex. `DbContext` |
| `Transient` | varje gång någon ber om den | Små, billiga, tillståndslösa objekt |

`InMemoryBookingRepository` är singleton *med avsikt*: listan ska överleva mellan anropen, annars försvinner bokningarna. `BookingService` är scoped. `ConsoleReceiptPrinter` är transient, för den har inget tillstånd alls.

## Den delade varukorgen

Nu ska Fjällstugans webbshop få en varukorg. Varje gäst har sin egen, så den registreras som scoped:

```csharp
public class BookingCart
{
    public List<string> Items { get; } = new();
}
```

`CheckoutService` lägger saker i varukorgen. Den har inga egna fält förutom varukorgen, så någon tänker: "den har ju inget eget tillstånd, singleton räcker".

```csharp
public class CheckoutService
{
    private readonly BookingCart cart;

    public CheckoutService(BookingCart cart)
    {
        this.cart = cart;
    }

    public void Add(string item) => cart.Items.Add(item);

    public IReadOnlyList<string> Items => cart.Items;
}
```

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddScoped<BookingCart>();          // en varukorg per gäst (per request)
services.AddSingleton<CheckoutService>();   // "den har ju inget eget tillstånd ..."

using var provider = services.BuildServiceProvider();

foreach (var guest in new[] { "Kalle", "Pelle", "Tjalle" })
{
    using var scope = provider.CreateScope();
    var checkout = scope.ServiceProvider.GetRequiredService<CheckoutService>();
    checkout.Add($"{guest}s stuga");
    Console.WriteLine($"{guest,-7} ser i sin varukorg: {string.Join(", ", checkout.Items)}");
}
```

Tre gäster, tre egna scopes. Kör programmet:

```
Kalle   ser i sin varukorg: Kalles stuga
Pelle   ser i sin varukorg: Kalles stuga, Pelles stuga
Tjalle  ser i sin varukorg: Kalles stuga, Pelles stuga, Tjalles stuga
```

Pelle ser Kalles stuga. I en riktig webbshop ser Pelle Kalles namn, adress och betalning.

Det här kallas en **captive dependency**. Singleton-tjänsten skapas *en* gång, och då får den *en* varukorg. Den varukorgen håller den sedan fången resten av programmets liv, oavsett hur många scopes som kommer och går. CheckoutService hade inget eget tillstånd, men den *höll* i någon annans.

## En rad som räddar dig

Containern kan upptäcka felet åt dig, men bara om du ber om det:

```csharp
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
```

```
Cannot consume scoped service 'BookingCart' from singleton 'CheckoutService'.
```

Programmet startar inte ens. Det är exakt vad du vill: ett fel vid start på din dator, i stället för ett dataläckage i produktion. ASP.NET slår på `ValidateScopes` automatiskt i utvecklingsmiljön, men **inte** i produktion. Om felet bara uppstår i en kodväg som inte körs under utveckling, hittar du det först när det är för sent.

Rättningen är att ge `CheckoutService` samma livstid som det den håller i:

```csharp
services.AddScoped<CheckoutService>();
```

```
Kalle   ser i sin varukorg: Kalles stuga
Pelle   ser i sin varukorg: Pelles stuga
Tjalle  ser i sin varukorg: Tjalles stuga
```

Tumregeln: **en tjänst får aldrig leva längre än något den beror på.** Singleton får bero på singleton. Scoped får bero på scoped och singleton. Transient får bero på allt, men ärver i praktiken den kortaste livstiden bland dem som använder den.

## Övning: livstider

🟢 Vilken livstid skulle du ge `PriceCalculator`, `IBookingRepository` (om den använde en `DbContext`) och `IReceiptPrinter`? Motivera.

🟡 En singleton beror på en transient. Är det ett problem? Vad händer med transienten?

🔴 På din LIA: hittar du ett ställe där en singleton höll i något som borde ha varit scoped? Om du inte minns ett, sök i ett öppet .NET-projekt på GitHub efter `AddSingleton` och granska tre registreringar.

<details>
<summary>Lösningsförslag</summary>

🟢 `PriceCalculator`: singleton. Den har inget tillstånd som ändras och reglerna är desamma för alla. `IBookingRepository` med `DbContext`: scoped, eftersom `DbContext` är scoped och repositoryt inte får leva längre än det. `IReceiptPrinter`: transient eller singleton, den har inget tillstånd. Båda fungerar, transient är det säkraste standardvalet.

🟡 Transienten skapas en gång, när singletonen skapas, och lever sedan lika länge som singletonen. Den blir i praktiken en singleton. Om transienten är tillståndslös märks det inte. Om den har tillstånd, eller håller i något scoped, har du samma problem som med varukorgen. `ValidateScopes` fångar bara scoped-fallet, inte transient-fallet.

🔴 Inget givet svar. Vanliga fynd är `HttpClient` som skapas fel, cacheklasser som håller i användardata, och tjänster som tar en `DbContext` i konstruktorn men registreras som singleton.

</details>

## Frågor att fundera på

- Vad är skillnaden mellan DIP, DI och en DI-container?
- Varför ska reglernas ordning stå synligt i composition root, och inte i registreringsordningen?
- Vad är en captive dependency, och varför är den farligare i en webbapp än i ett konsolprogram?
- Varför räcker det inte att `ValidateScopes` är påslaget i utvecklingsmiljön?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
