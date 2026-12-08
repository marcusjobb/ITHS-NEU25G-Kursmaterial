# Lektion 5: OCP och LSP, eller när en regel ljuger

På förmiddagen slutade vi med en växande lista av rabatter mitt i `PriceCalculator`. Varje ny kampanj betyder en ny rad i samma metod, och varje gång risken att ordningen blir fel. Nu gör vi något åt det.

## OCP: öppen för utökning, stängd för ändring

Open/Closed Principle formulerades av Bertrand Meyer 1988. I den form vi använder idag betyder den: **det ska gå att lägga till nytt beteende utan att ändra kod som redan fungerar.**

Det låter omöjligt tills man ser tricket. Man lägger det som *varierar* bakom en abstraktion, och låter den stabila koden prata med abstraktionen.

I Fjällstugan är det rabatterna som varierar. Prisberäkningen i sig, att summera nätter och tillämpa regler, är stabil.

```csharp
public interface IPriceRule
{
    string Name { get; }
    decimal Apply(decimal total, BookingRequest request);
}
```

Varje rabatt blir en egen klass, i en egen fil:

```csharp
public class WeeklyDiscountRule : IPriceRule
{
    public string Name => "Veckorabatt";

    public decimal Apply(decimal total, BookingRequest request) =>
        request.Nights >= 7 ? total * 0.9m : total;
}
```

```csharp
public class RegularCustomerDiscountRule : IPriceRule
{
    public string Name => "Stammisrabatt";

    public decimal Apply(decimal total, BookingRequest request) =>
        request.IsRegularCustomer ? total - 150m : total;
}
```

```csharp
public class ChildDiscountRule : IPriceRule
{
    private const decimal DiscountPerChildAndNight = 100m;

    public string Name => "Barnrabatt";

    public decimal Apply(decimal total, BookingRequest request) =>
        total - request.Children * request.Nights * DiscountPerChildAndNight;
}
```

Och `PriceCalculator` vet inte längre vilka regler som finns. Den får dem i konstruktorn och kör dem i ordning:

```csharp
public class PriceCalculator
{
    private const decimal WeekendSurcharge = 1.25m;
    private readonly IReadOnlyList<IPriceRule> rules;

    public PriceCalculator(IReadOnlyList<IPriceRule> rules)
    {
        this.rules = rules;
    }

    public decimal Calculate(BookingRequest request)
    {
        decimal total = BasePrice(request);

        // Reglerna körs i listans ordning. Ordningen är affärslogik (vecka 1: 15 kr).
        foreach (var rule in rules)
        {
            total = rule.Apply(total, request);
        }
        return total;
    }

    public decimal BasePrice(BookingRequest request)
    {
        decimal total = 0;
        for (int night = 0; night < request.Nights; night++)
        {
            total += PriceForNight(request.RoomType, request.CheckIn.AddDays(night));
        }
        return total;
    }

    private static decimal PriceForNight(RoomType roomType, DateTime date)
    {
        decimal price = roomType switch
        {
            RoomType.Standard => 895m,
            RoomType.Family => 1295m,
            RoomType.Suite => 2450m,
            _ => 0m // samma som Pelles kod: okänd rumstyp kostar ingenting
        };
        return date.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday ? price * WeekendSurcharge : price;
    }
}
```

Sportlovsrabatt nästa år? En ny klass och en rad där listan skapas. `PriceCalculator` rörs inte.

Det här mönstret har ett namn: **Strategy**. Ett beteende som varierar läggs bakom ett interface, och den som använder det väljer implementation utan att veta hur den fungerar inuti. Här kör vi flera strategier efter varandra. Vi återkommer till design patterns om ett par veckor, men ni har redan använt ett.

Lägg märke till att ordningen inte försvann, den **flyttade**. Den står nu i listan, på ett ställe, synligt:

```csharp
var calculator = new PriceCalculator([new WeeklyDiscountRule(), new RegularCustomerDiscountRule()]);
```

## Testerna från vecka 1

Karakteriseringstesterna går att skriva om mot den nya koden. Med Pelles två regler i Pelles ordning ger de exakt samma priser:

```csharp
public class PriceRuleTests
{
    private static readonly IReadOnlyList<IPriceRule> PelleOrder =
        [new WeeklyDiscountRule(), new RegularCustomerDiscountRule()];

    [Theory]
    [InlineData("2026-12-07", 2, 1, false, 1790.00)]
    [InlineData("2026-12-11", 2, 1, false, 2237.50)]
    [InlineData("2026-12-07", 7, 2, false, 8741.25)]
    [InlineData("2026-12-07", 7, 2, true, 8591.25)]
    [InlineData("2026-12-07", 0, 1, true, -150.00)]
    public void Calculate_WithPelleRules_GivesSamePricesAsWeekOne(string checkIn, int nights, int roomType, bool isRegular, double expected)
    {
        var calculator = new PriceCalculator(PelleOrder);
        var request = new BookingRequest((RoomType)roomType, DateTime.Parse(checkIn), nights, isRegular);

        Assert.Equal((decimal)expected, calculator.Calculate(request));
    }
}
```

Alla gröna. Det är det som gör att man vågar: strukturen är helt ny, beteendet är exakt detsamma.

## Kvittot

Receptionen vill att kvittot ska visa vad gästen sparade på varje rabatt. Det går fint med regellistan. Kör varje regel, jämför före och efter:

```csharp
public record ReceiptLine(string RuleName, decimal Saved);
```

```csharp
public class SavingsReport
{
    // Kvittot: "Du sparade X kr" per regel. Bygger på antagandet att en regel aldrig höjer priset.
    public IReadOnlyList<ReceiptLine> Create(BookingRequest request, decimal startPrice, IReadOnlyList<IPriceRule> rules)
    {
        var lines = new List<ReceiptLine>();
        decimal total = startPrice;
        foreach (var rule in rules)
        {
            decimal after = rule.Apply(total, request);
            lines.Add(new ReceiptLine(rule.Name, total - after));
            total = after;
        }
        return lines;
    }
}
```

Och så kommer marknad med en idé: **jultillägg**, 20 % för incheckning 20–31 december. "Det är ju också en prisregel, och interfacet finns redan!"

```csharp
public class ChristmasSurchargeRule : IPriceRule
{
    public string Name => "Jultillägg";

    public decimal Apply(decimal total, BookingRequest request) =>
        request.CheckIn.Month == 12 && request.CheckIn.Day is >= 20 and <= 31 ? total * 1.2m : total;
}
```

Den kompilerar. OCP fungerar perfekt, ingenting annat behövde ändras. En familj med två barn, stammisar, bokar familjestugan i en vecka från 23 december. Så här ser kvittot ut (beloppen avrundade till två decimaler):

```
Grundpris: 9712,50
Jultillägg: Du sparade -1942,50 kr
Veckorabatt: Du sparade 1165,50 kr
Stammisrabatt: Du sparade 150,00 kr
Barnrabatt: Du sparade 1400,00 kr
Att betala: 8939,50
```

*Du sparade −1 942,50 kr.* Priset är rätt. Kvittot ljuger.

## LSP: kontraktet är mer än signaturen

Barbara Liskov formulerade principen 1987: om ett program fungerar med en typ, ska det fungera lika bra med varje subtyp av den. Det är inte en regel om att metoderna ska ha rätt namn och parametrar. Det kontrollerar kompilatorn redan. Det är en regel om **beteende**.

`SavingsReport` byggde på ett antagande som stod i en kommentar men ingen annanstans: *en regel höjer aldrig priset*. Alla tre rabatterna höll det löftet. Jultillägget bröt det. Typsystemet kunde inte se det, eftersom löftet aldrig skrevs in i typerna.

Ett **kontraktstest** gör löftet körbart. Samma test körs mot alla implementationer:

```csharp
public static TheoryData<IPriceRule> Discounts => new()
{
    new WeeklyDiscountRule(), new RegularCustomerDiscountRule(), new ChildDiscountRule(), new ChristmasSurchargeRule()
};

// Kontraktstest: gäller för ALLA regler som kallar sig rabatt
[Theory]
[MemberData(nameof(Discounts))]
public void Discount_NeverIncreasesPrice(IPriceRule rule)
{
    var request = new BookingRequest(RoomType.Standard, DateTime.Parse("2026-12-23"), 7, true, Children: 1);

    Assert.True(rule.Apply(10000m, request) <= 10000m, $"{rule.Name} höjde priset");
}
```

```
Failed PriceRuleTests.Discount_NeverIncreasesPrice(rule: ChristmasSurchargeRule { Name = "Jultillägg" })
   Jultillägg höjde priset
```

## Två sätt att laga det

**Ändra kontraktet:** kalla det "prisjustering" och låt kvittot hantera tillägg också. Ärligt, men varje klass som använder `IPriceRule` måste nu klara båda riktningarna.

**Dela typen:** skilj på regler som lovar att aldrig höja priset och regler som inte lovar det.

```csharp
/// <summary>En prisregel som aldrig höjer priset. Kvittot och kontraktstestet bygger på det.</summary>
public interface IDiscountRule : IPriceRule
{
}
```

Rabatterna implementerar `IDiscountRule`, jultillägget bara `IPriceRule`. `SavingsReport` och kontraktstestet tar `IDiscountRule`. Nu *kan* man inte längre skicka ett tillägg till kvittot, för kompilatorn säger nej. Löftet har flyttat från en kommentar in i typsystemet.

Jultillägget räknas nu in i grundpriset innan rabatterna, och kvittot visar bara regler som lovar att sänka priset. Alla tester är gröna och kvittot säger sanningen:

```
Grundpris: 11655,00
Veckorabatt: Du sparade 1165,50 kr
Stammisrabatt: Du sparade 150,00 kr
Barnrabatt: Du sparade 1400,00 kr
Att betala: 8939,50
```

Det är inte självklart vilken lösning som är bäst. Det beror på hur många som använder `IPriceRule`, och hur ofta tillägg kommer att dyka upp. Men båda är bättre än ett kvitto som ljuger.

## OCP kan också överdrivas

Varje abstraktion är en gissning om vad som kommer att ändras. Gissar du rätt slipper du ändra kod. Gissar du fel har du byggt en struktur som ingen behöver och som alla måste förstå. En tumregel som många team använder: **abstrahera när du ser den tredje varianten**, inte vid den första. Fjällstugan hade tre rabatter och en fjärde på väg. Det var dags.

## Övning: hitta kontraktet

🟢 Titta på `ChildDiscountRule`. Kan den bryta kontraktet "aldrig höja priset"? Kan den bryta något *annat* rimligt kontrakt?

🟡 Skriv ett kontraktstest som säger att en rabatt aldrig får ge ett negativt pris. Vilka regler klarar det?

🔴 Hitta ett LSP-brott i .NET:s egna klasser. Tips: vad händer om du anropar `Add` på en `ReadOnlyCollection<T>` via interfacet `ICollection<T>`?

<details>
<summary>Lösningsförslag</summary>

🟢 Barnrabatten höjer aldrig priset, så den håller kontraktet. Men den kan ge ett **negativt** pris: en natt i standardstugan på en vardag kostar 895 kr, och med nio barn blir det 895 − 900 = −5 kr. Är "aldrig negativt" ett kontrakt? Det har ingen skrivit ner. Precis som Pelles −150 kr i vecka 1.

🟡 Testet kan se ut så här. Både stammisrabatten och barnrabatten kan ge negativt pris med låga startbelopp:

```csharp
[Theory]
[MemberData(nameof(Discounts))]
public void Discount_NeverGivesNegativePrice(IDiscountRule rule)
{
    var request = new BookingRequest(RoomType.Standard, DateTime.Parse("2026-12-07"), 1, true, Children: 3);

    Assert.True(rule.Apply(100m, request) >= 0m, $"{rule.Name} gav negativt pris");
}
```

🔴 `ReadOnlyCollection<T>` implementerar `ICollection<T>`, som har `Add`. Anropet kastar `NotSupportedException`. Kod som tar emot en `ICollection<T>` och lägger till något fungerar med en `List<T>` men kraschar med en `ReadOnlyCollection<T>`. Det är ett klassiskt LSP-brott, och det är därför `IReadOnlyCollection<T>` finns.

</details>

## Frågor att fundera på

- Vad är skillnaden mellan en typs signatur och dess kontrakt?
- Var stod kontraktet "en regel höjer aldrig priset" innan vi skrev testet?
- När är det för tidigt att införa en abstraktion som `IPriceRule`?

Fortsättning på torsdag: [Lektion 6: ISP och DIP](06_isp_och_dip.md)

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
