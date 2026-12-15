# Repository, Unit of Work och test doubles

I förmiddags tränade vi på att skriva tester. Nu får testerna ett problem: ankshopen ska ta betalt, spara ordrar och skicka mejl. Det är tre saker som du inte vill göra på riktigt varje gång du kör `dotnet test`. Den här lektionen handlar om att skilja *logiken* från *omvärlden*, så att logiken går att testa.

Röd tråd: **webbshopen för begagnade gummiankor**. Kundvagn, porto och rabattkuponger. Blazor-sidan är tunn och visar bara det som domänklasserna räknat ut, så **vi riktar våra tester mot domänlogiken, inte mot Blazor-komponenterna**. Den biten bygger vi inte i kursen. Du känner redan igen mönstret från DI-lektionen i vecka 50, där `IBookingRepository` dök upp. Nu tar vi reda på varför det såg ut så.

Koden finns i [`duckshop_monster`](../examples/duckshop_monster/).

## Problemet: kassan som vet för mycket

Första versionen av kassan sparade ordrarna i en lista rakt i klassen:

```csharp
public sealed class CheckoutService
{
    public List<Order> Orders { get; } = [];

    public Order Checkout(Cart cart)
    {
        // räkna, betala, ...
        Orders.Add(order);
        return order;
    }
}
```

Det fungerar. Men tre saker skaver:

- Kassan **vet var** ordrarna bor. Vill du spara i en databas måste du öppna kassan.
- Testet måste titta i just den listan.
- Vill du testa betalningen utan att dra pengar? Det går inte, det står `new` någonstans.

Vi löser det i två steg: först lagringen, sedan allt annat som pratar med omvärlden.

## Repository: någon annan har hand om lagringen

Ett **repository** är ett objekt som låter resten av koden spara och hämta saker, utan att veta *hur* eller *var*. Det är en liknelse som är lätt att komma ihåg: du lämnar en jacka i garderoben och får en bricka. Du vet inte om jackan hänger på krok 4 eller ligger i ett förråd. Du bryr dig inte.

```csharp
public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
    Order? Find(Guid id);
}
```

Första implementationen är en lista i minnet:

```csharp
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders.ToList();
    public Order? Find(Guid id) => orders.FirstOrDefault(order => order.Id == id);
}
```

Kassan tar emot interfacet i konstruktorn, som du lärt dig. Nu vet den inte längre var ordrarna hamnar.

### Hur vet vi att två repositories är utbytbara? Kontraktstester

Att två klasser implementerar samma interface betyder bara att *signaturerna* stämmer. Det säger inget om att de *beter sig* likadant. Därför skriver man **kontraktstester**: testerna skrivs en gång mot interfacet, och körs sedan mot varje implementation.

```csharp
public abstract class OrderRepositoryContract
{
    protected abstract IOrderRepository CreateRepository();

    [Fact]
    public void Add_ThenFind_ReturnsTheSameOrder()
    {
        IOrderRepository repository = CreateRepository();
        Order order = TestOrders.Create();

        repository.Add(order);
        Order? found = repository.Find(order.Id);

        Assert.NotNull(found);
        Assert.Equal(order.Id, found.Id);
        Assert.Equal(order.Total, found.Total);
    }

    // ... tre tester till: tomt från början, okänt id ger null, ordningen bevaras
}
```

Och så två små klasser som bara säger *hur* ett repository skapas:

```csharp
public class InMemoryOrderRepositoryTests : OrderRepositoryContract
{
    protected override IOrderRepository CreateRepository() => new InMemoryOrderRepository();
}

public sealed class JsonFileOrderRepositoryTests : OrderRepositoryContract, IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"orders-{Guid.NewGuid()}.json");

    protected override IOrderRepository CreateRepository() => new JsonFileOrderRepository(path);

    public void Dispose() { if (File.Exists(path)) File.Delete(path); }
}
```

Kör `dotnet test`: samma fyra tester, två lagringar, åtta tester i listan, alla gröna. Ordrarna sparas nu i en fil i stället för i minnet, och **inte ett enda test behövde ändras**. Det är vad ett repository lovar.

### Trade-offs: när är ett repository bra, och när är det i vägen?

Det här är en av de mest omdiskuterade frågorna i .NET-världen, så var kritiska.

| Läge | Repository? |
|---|---|
| Du vill byta lagring, eller ha en enkel fake i testerna | Ja, det är precis vad det är till för. |
| Du använder EF Core och bara vill hämta och spara | Troligen onödigt: `DbSet<Order>` *är* ett repository, och `DbContext` är ett Unit of Work. Att lägga ett generiskt `IRepository<T>` ovanpå ger ett lager som mest vidarebefordrar anrop. |
| Du har riktiga frågor i domänspråket (`OrdersForCustomer`, `UnpaidOlderThan(days)`) | Ja, ett *specifikt* repository med metoder som beskriver affären, inte en generell `GetAll().Where(...)`. |
| Du skickar ut `IQueryable<T>` ur repositoryt | Var försiktig. Då läcker databasen ut igen, och testerna beror på hur EF översätter uttrycken. |

Tumregel: skriv ett repository när du *har* ett skäl (byta lagring, isolera i test, domänfrågor). "Alla gör så" är inte ett skäl.

## Test doubles: byt ut det farliga mot något harmlöst

Kassan har fyra beroenden som pratar med omvärlden:

```csharp
public sealed class CheckoutService(
    IOrderRepository orders,
    IPaymentGateway payments,
    IClock clock,
    IConfirmationSender confirmations)
```

I ett test vill du inte dra pengar, skicka mejl eller bero på att klockan visar rätt dag. En **test double** är något som tar beroendets plats i ett test. Namnet kommer från stuntmän (*stunt double*): någon som gör det farliga åt skådespelaren.

Det finns fem sorter, och man blandar ihop dem hela tiden:

| Sort | Vad den gör | Exempel i ankshopen |
|---|---|---|
| **Dummy** | Skickas med för att koden kräver det, men används aldrig. | Alla fyra beroenden när kundvagnen är tom och kassan kastar innan något annat händer. |
| **Stub** | Ger färdiga svar. | Klockan som alltid säger 17 december, betalningen som alltid lyckas. |
| **Fake** | Riktig implementation, men förenklad. | `InMemoryOrderRepository`. |
| **Spy** | Gör sitt jobb och skriver upp vad som hände, så att testet kan titta efteråt. | `SpyConfirmationSender` som sparar alla skickade ordrar i en lista. |
| **Mock** | Vi *förväntar* oss ett visst anrop och kontrollerar att det skedde. | "Betalningen debiterades exakt en gång med 1 200 kr." |

Skillnaden mellan stub och mock är värd att lära sig: en stub är en *indata* till testet (den svarar), en mock är en *utdata* som vi kontrollerar (den blev anropad).

### NSubstitute: skapa dem utan att skriva klasser

Fake och spy skriver man ofta själv, ett par rader. Stub och mock vill man inte skriva för hand varje gång, och då använder man ett bibliotek. Vi använder **NSubstitute**:

```csharp
private readonly IPaymentGateway payments = Substitute.For<IPaymentGateway>();
private readonly IClock clock = Substitute.For<IClock>();

public CheckoutServiceTests()
{
    clock.Today.Returns(new DateOnly(2026, 12, 17));          // stub
    payments.Charge(Arg.Any<decimal>()).Returns(true);        // stub
}
```

`Substitute.For<T>()` skapar ett objekt som implementerar interfacet. `Returns` bestämmer vad det svarar. Mocken kontrollerar du efteråt:

```csharp
[Fact]
public void Checkout_Success_ChargesTheTotalExactlyOnce()
{
    var cart = new Cart();
    cart.Add(Ducks.RareSanta);   // 1 200 kr: fri frakt

    checkout.Checkout(cart);

    payments.Received(1).Charge(1200m);
}

[Fact]
public void Checkout_EmptyCart_ThrowsBeforeTouchingThePaymentGateway()
{
    Assert.Throws<InvalidOperationException>(() => checkout.Checkout(new Cart()));

    payments.DidNotReceive().Charge(Arg.Any<decimal>());
}
```

`Received(1)` betyder "anropad exakt en gång med de här argumenten". `DidNotReceive()` betyder "aldrig anropad". Båda faller om det inte stämmer.

Ändra stubben mitt i ett test när du vill prova det som går fel:

```csharp
[Fact]
public void Checkout_PaymentDeclined_SavesAndConfirmsNothing()
{
    payments.Charge(Arg.Any<decimal>()).Returns(false);
    var cart = new Cart();
    cart.Add(Ducks.Classic);

    Assert.Throws<PaymentDeclinedException>(() => checkout.Checkout(cart));

    Assert.Empty(orders.All());
    Assert.Empty(confirmations.Sent);
}
```

Notera att det inte finns någon betalning på riktigt här. Du provar felfallet, som du knappast kan provoka fram med riktiga pengar.

### Trade-offs: mocka inte allt

Det här är den vanligaste fällan efter att man lärt sig ett mock-bibliotek: man mockar *allt*.

- **Mocks låser fast hur koden gör.** `payments.Received(1).Charge(...)` är rätt, för betalningen *är* affärsbeteendet. Men om du kontrollerar att tre privata hjälpmetoder anropades i viss ordning, då testar du implementationen. Och minns lektion 8: testet ska gå sönder när *beteendet* ändras, inte när koden städas.
- **Föredra fake framför mock när du kan.** `InMemoryOrderRepository` gör att testet kan fråga "finns ordern?" (tillstånd) i stället för "anropades `Add`?" (beteende). Det första överlever en refaktorering.
- **Mocka bara det du äger kontraktet till.** Mocka inte klasser från tredje part, skriv ett eget litet interface runt dem (som `IClock` och `IPaymentGateway`).
- **Mycket mockning är en lukt.** Behöver du sju substitut för att testa en klass, har klassen sju beroenden. Då är det klassen som är problemet, inte testet.

### Och testpyramiden?

Det här hänger ihop med pyramiden från i förmiddags. Test doubles är det som håller ett test i botten: snabbt (inget nätverk), isolerat (ingen riktig betalning) och förutsägbart (klockan står still). `JsonFileOrderRepositoryTests` som skriver till disk är å andra sidan ett **integrationstest**, och det är okej, men det hör hemma högre upp och tar längre tid. Ha båda sorterna, medvetet.

## Unit of Work: allt eller inget

Ett köp ändrar två saker: det skapas en order, och lagersaldot minskar. Går det ena igenom men inte det andra har du en order för en anka som inte finns. Ett **Unit of Work** (arbetsenhet) samlar ändringarna och genomför dem tillsammans, eller inte alls.

```csharp
public sealed class UnitOfWork(IOrderRepository orders, IStockRepository stock)
{
    private readonly List<Order> pendingOrders = [];
    private readonly List<(Product Product, int Quantity)> pendingSales = [];

    public void RegisterOrder(Order order) => pendingOrders.Add(order);
    public void RegisterSale(Product product, int quantity) => pendingSales.Add((product, quantity));

    public void Commit()
    {
        // Kontrollera allt först. Går något fel ska ingenting ha ändrats.
        foreach (var sale in pendingSales.GroupBy(s => s.Product))
        {
            if (stock.Available(sale.Key) < sale.Sum(s => s.Quantity))
            {
                throw new InvalidOperationException($"Det finns inte nog av {sale.Key.Name}.");
            }
        }

        foreach (var (product, quantity) in pendingSales) stock.Remove(product, quantity);
        foreach (Order order in pendingOrders) orders.Add(order);

        Rollback();
    }

    public void Rollback()
    {
        pendingOrders.Clear();
        pendingSales.Clear();
    }
}
```

Och testet som visar poängen:

```csharp
[Fact]
public void Commit_NotEnoughStock_ChangesNothingAtAll()
{
    unitOfWork.RegisterOrder(TestOrders.Create());
    unitOfWork.RegisterSale(Ducks.Pirate, 1);       // finns
    unitOfWork.RegisterSale(Ducks.RareSanta, 2);    // finns bara 1

    Assert.Throws<InvalidOperationException>(() => unitOfWork.Commit());

    Assert.Empty(orders.All());
    Assert.Equal(2, stock.Available(Ducks.Pirate));   // inte ens den första försäljningen genomfördes
}
```

Det här är en förenklad version, som du aldrig skulle skriva själv i produktion. I EF Core gör `DbContext` exakt det här: du anropar `Add`, `Remove` och ändrar objekt, och inget sparas förrän `SaveChanges()`, som gör allt i en databastransaktion. Använder du EF Core har du alltså redan både repository (`DbSet`) och Unit of Work (`DbContext`). Syftet med den här lilla versionen är att du ska förstå *vad* de gör, så att du känner igen dem och kan bedöma när du behöver bygga något eget ovanpå.

## Proffsens tips

Det vanligaste jag ser på LIA-platser är **tre lager som bara skickar vidare**: en controller som anropar en service som anropar ett repository som anropar `DbContext`, och ingen av dem gör något. Fråga alltid: *vad lägger det här lagret till?* Är svaret "ingenting, men det är så vi gör", ta bort det. Det är som att ha tre personer i kö för att lämna en blankett: ingen av dem läser den, alla stämplar bara.

Och mocka med måtta. Ett test fullt av `Received()` är som en kladdkaka där du bedömer den på hur länge den stod i ugnen i stället för på hur den smakar.

## Sammanfattning

- **Repository:** lagringen gömd bakom ett interface. Bra när du vill byta lagring eller testa enkelt, onödigt lager ovanpå EF Core för enkla fall.
- **Kontraktstester:** skriv testerna en gång, kör dem mot varje implementation.
- **Test doubles:** dummy (används aldrig), stub (svarar), fake (enkel riktig), spy (skriver upp), mock (kontrolleras efteråt).
- **NSubstitute:** `Substitute.For`, `Returns`, `Received`, `DidNotReceive`.
- **Föredra fake framför mock**, och mocka bara det du äger kontraktet till.
- **Unit of Work:** samla ändringar, genomför allt eller inget. EF Core:s `DbContext` är redan ett.

Övningarna står i [14_repository_ovningar.md](../exercises/14_repository_ovningar.md).

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
