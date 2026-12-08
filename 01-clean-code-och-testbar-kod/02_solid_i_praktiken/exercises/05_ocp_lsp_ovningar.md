# Övningar lektion 5: OCP och LSP

Utgå från er egen version av Fjällstugan, med barnrabatten ni gjorde live. Klasserna nedan (`INightSurcharge`, `IDiscount`, `PriceCalculator.CreateDefault`) finns också i `fjallstugan_claude` i vecka 1, så ni kan jämföra.

Börja på 🟢.

## 🟢 1. Midsommartillägg, utan att röra något befintligt

Nätterna 19–21 juni ska kosta 20 % mer.

1. Skriv klassen `MidsummerSurcharge`, som implementerar `INightSurcharge`.
2. Koppla in den.
3. Skriv ett test först. Tips: söndag 20 juni 2027 är inte helg, så bara midsommartillägget gäller. En natt i standardrummet (895 kr) ska då kosta 895 × 1,20.
4. Räkna: hur många *befintliga* filer behövde ni ändra? Är det ett OCP-brott?

<details>
<summary>Lösningsförslag</summary>

```csharp
namespace Fjallstugan.Pricing;

/// <summary>Nätterna 19–21 juni kostar 20 % mer.</summary>
public sealed class MidsummerSurcharge : INightSurcharge
{
    private const decimal SurchargeRate = 0.20m;
    private const int June = 6;
    private const int FirstDay = 19;
    private const int LastDay = 21;

    public string Name => "Midsommartillägg";

    public decimal SurchargeFor(DateOnly night, decimal nightlyRate) =>
        IsMidsummerNight(night) ? nightlyRate * SurchargeRate : 0m;

    private static bool IsMidsummerNight(DateOnly night) =>
        night.Month == June && night.Day is >= FirstDay and <= LastDay;
}
```

I `CreateDefault` läggs `new MidsummerSurcharge()` till i listan med tillägg. Testet:

```csharp
[Fact]
public void Calculate_OneNightOnMidsummerSunday_Adds20Percent()
{
    var request = new BookingRequest("Test", new DateOnly(2027, 6, 20), 1, RoomType.Standard);

    PriceBreakdown price = PriceCalculator.CreateDefault().Calculate(request);

    Assert.Equal(895m * 1.20m, price.Total);
}
```

En befintlig fil ändras: `PriceCalculator.cs`, en rad i `CreateDefault`. Logiken i `Calculate` rörs inte. Det är OCP i praktiken: *stängd för ändring* betyder inte noll ändrade filer, det betyder att den beräkning som redan fungerar inte öppnas. Raden i `CreateDefault` är den enda platsen där man bestämmer vilka regler som gäller, och det är avsikten.

</details>

## 🟡 2. Kontraktstest för tillägg

`INightSurcharge` har ett kontrakt som ingen har skrivit ner: tillägget för en natt är aldrig negativt, och aldrig större än ett helt nattpris. Skriv ett test som kontrollerar det för *alla* tillägg, för varje natt under ett helt år.

Tips: `[Theory]` med `[MemberData]` som lämnar tilläggen, och `Assert.InRange`.

<details>
<summary>Lösningsförslag</summary>

```csharp
public static TheoryData<INightSurcharge> Surcharges => new()
{
    new WeekendSurcharge(),
    new ChristmasSurcharge(),
    new MidsummerSurcharge()
};

[Theory]
[MemberData(nameof(Surcharges))]
public void SurchargeFor_EveryNightOfTheYear_IsBetweenZeroAndOneNightlyRate(INightSurcharge surcharge)
{
    const decimal nightlyRate = 895m;
    var night = new DateOnly(2027, 1, 1);

    for (int day = 0; day < 365; day++)
    {
        decimal amount = surcharge.SurchargeFor(night.AddDays(day), nightlyRate);

        Assert.InRange(amount, 0m, nightlyRate);
    }
}
```

Alla tre tilläggen klarar kontraktet. Det är värt något: när någon lägger till ett fjärde tillägg körs samma test mot det utan att man skriver något nytt. Det är LSP som ett test: *varje* `INightSurcharge` ska gå att använda där kalkylatorn förväntar sig en.

</details>

## 🟡 3. Samma sak för rabatter, och nu blir något rött

Kontraktet för `IDiscount` är: rabatten är aldrig negativ och aldrig större än summan den räknas på. Skriv ett kontraktstest för alla rabatter, med `currentTotal` satt till 100 kr och en bokning som uppfyller alla rabatters villkor.

Vilka rabatter klarar inte kontraktet? Är det ett riktigt fel, eller en orealistisk testsiffra?

<details>
<summary>Lösningsförslag</summary>

```csharp
public static TheoryData<IDiscount> Discounts => new()
{
    new WeeklyDiscount(),
    new RegularCustomerDiscount(),
    new ChildDiscount()
};

[Theory]
[MemberData(nameof(Discounts))]
public void DiscountFor_SmallTotal_NeverExceedsTheTotal(IDiscount discount)
{
    var request = new BookingRequest("Test", new DateOnly(2026, 12, 7), 7, RoomType.Standard,
        isRegularCustomer: true, hasChildren: true);

    decimal amount = discount.DiscountFor(request, currentTotal: 100m);

    Assert.InRange(amount, 0m, 100m);
}
```

`WeeklyDiscount` klarar det (10 % av 100 är 10). `RegularCustomerDiscount` ger 150 kr och `ChildDiscount` ger 200 kr per natt, alltså mer än 100 kr. I referenskoden får `ChildDiscount` 1 400 kr för sju nätter.

I verkligheten är totalen aldrig 100 kr, eftersom billigaste natten är 895 kr. Testsiffran är orealistisk idag. Men kontraktet säger ingenting om att priserna *alltid* är höga, och `PriceCalculator` lagar felet tyst med `Math.Max(total, 0m)`. Det är precis det som hände Pelle med −150 kr, fast nu gömt.

</details>

## 🔴 4. Var ska felet lagas?

Rabatterna bryter kontraktet i övning 3. Det finns två ställen att laga det på:

- **A:** i varje rabatt (`Math.Min(belopp, currentTotal)`).
- **B:** i `PriceCalculator`, som redan har `Math.Max(total, 0m)`.

Vilket väljer ni, och varför? Vad säger LSP? Vad händer med en ny rabatt som skrivs om ett halvår av någon som inte läst det här?

<details>
<summary>Lösningsförslag</summary>

Det finns inget givet svar, men ett resonemang håller bättre än det andra.

**A** flyttar löftet till den som lovar det. Varje rabatt håller kontraktet, och testet från övning 3 blir grönt. En ny rabatt som bryter kontraktet fångas av samma test. Så här:

```csharp
public decimal DiscountFor(BookingRequest request, decimal currentTotal) =>
    request.IsRegularCustomer ? Math.Min(Amount, currentTotal) : 0m;
```

**B** låter kalkylatorn skydda sig själv. Det fungerar, men felet göms: totalen blir 0 kr, och den *visade* rabatten på kvittot är fortfarande för stor. Kvittot ljuger igen.

LSP säger att subtypen ska hålla basens kontrakt. Alltså hör kontraktet hemma i `IDiscount` och i testet, inte som ett skyddsnät hos användaren. Behåll gärna `Math.Max` som sista försvar, men låt testet i övning 3 vara det som larmar.

Om ni valde B och motiverade det med "färre ändringar" är det en vanlig och rimlig avvägning. Poängen är att ni vet vad ni gömmer.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
