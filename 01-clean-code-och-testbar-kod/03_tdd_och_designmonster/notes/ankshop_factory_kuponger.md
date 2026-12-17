# Demo: Factory för rabattkuponger i ankshopen

Kalle skriver `julanka10` med gemener. Pelle skriver `  JulAnka10 ` med mellanslag. Tjalle skriver `FUSKKOD` och hoppas på det bästa.
Tre kunder, tre stavningar, och kassan ska reda ut alltihop utan att krascha.

Problemet i den här demon är inte att skapa en kupong. Det är att **kunskapen om hur en kupong ser ut** hamnar på flera ställen: i kassan, på adminsidan, i testet.
Ändrar någon minimiordern på ett ställe har kupongen plötsligt två regler. Det kallas *Shotgun Surgery*: en ändring kräver att du öppnar tio filer, och du glömmer en.

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `Coupon.cs`

Kupongen är bara data, så den är en `record`. Den ändras aldrig efter att den skapats.

```csharp
namespace AnkFactory;

public record Coupon(string Code, int Percent, decimal MinimumOrder, DateOnly ExpiresOn, bool FreeShipping = false);
```

`FreeShipping` har ett standardvärde (`false`), så de flesta kuponger slipper nämna det.

## `CouponFactory.cs`

Här är det enda stället i programmet som vet vilka kuponger som finns:

```csharp
namespace AnkFactory;

// All kunskap om hur en kupong ser ut finns här och ingen annanstans.
public sealed class CouponFactory
{
    public Coupon? Create(string code) => code.Trim().ToUpperInvariant() switch
    {
        "JULANKA10" => new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31)),
        "ANKA20" => new Coupon("ANKA20", Percent: 20, MinimumOrder: 500m, ExpiresOn: new DateOnly(2027, 1, 15)),
        "GRATISFRAKT" => new Coupon("GRATISFRAKT", Percent: 0, MinimumOrder: 0m, ExpiresOn: new DateOnly(2027, 1, 31), FreeShipping: true),
        _ => null
    };
}
```

Tre saker att lägga märke till. `Trim()` och `ToUpperInvariant()` gör att `  JulAnka10 ` räknas som `JULANKA10`. Alla `new Coupon(...)` finns på ett ställe. Och en okänd kod ger `null` och inget undantag: kunder skriver fel varje dag, och det är inget undantagsfall, det är vardag.

## `Program.cs`

Programmet visar problemet först, och lösningen sedan. Mönstret får sitt namn efter att problemet visats.

```csharp
using AnkFactory;

Console.WriteLine("--- Problemet: new på flera ställen (Shotgun Surgery) ---");
var checkoutCoupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31));
var adminCoupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 250m, ExpiresOn: new DateOnly(2026, 12, 31)); // någon ändrade bara här
Console.WriteLine($"Kassan säger minsta order {checkoutCoupon.MinimumOrder} kr, adminsidan säger {adminCoupon.MinimumOrder} kr. Samma kupong, två regler.");

Console.WriteLine();
Console.WriteLine("--- Lösningen: en factory ---");
var factory = new CouponFactory();

foreach (var typed in new[] { "JULANKA10", "julanka10", "  JulAnka10 ", "ANKA20", "GRATISFRAKT", "FUSKKOD" })
{
    var coupon = factory.Create(typed);
    Console.WriteLine(coupon is null
        ? $"'{typed}' -> okänd kod (null, inget undantag: kunder skriver fel varje dag)"
        : $"'{typed}' -> {coupon.Code}: {coupon.Percent} %, minst {coupon.MinimumOrder} kr, gratis frakt: {coupon.FreeShipping}");
}
```

Kör det och titta på utskriften. Kassan och adminsidan är oense om minsta order i första delen. I andra delen finns bara ett svar.

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

**Trade-off:** `switch`en växer med varje ny kupong. Vid tre kuponger är den rätt. Vid trettio hör kupongerna hemma i en tabell eller en konfigurationsfil, och factoryn läser därifrån.

**Fråga dig innan du skapar en factory:** skapas objektet på *ett* ställe, och alltid på samma sätt? Då räcker `new`. Factoryn lönar sig först när skapandet har regler (trimma, versaler, okänd kod) eller sprids över flera platser.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
