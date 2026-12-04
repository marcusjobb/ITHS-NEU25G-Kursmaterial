# Fjällstugan: Pelles original

Pelles bokningssystem från 2014. Koden i `Fjallstugan/BokningsHanterare.cs` är orörd, med flit. Det här är startprojektet.

Två versioner att jämföra med när du gjort uppgiften själv: [Marcus version från lektionen](../fjallstugan_marcus/) och [Claudes version med SOLID](../fjallstugan_claude/).

Här under finns all kod från [lektion 2](../../notes/02_vad_kostar_dalig_kod.md) och [lektion 3](../../notes/03_sakerhetsnat_med_tester.md), samlad i den ordning vi gick igenom den. Läs förklaringarna i läsversionerna. Här står koden.

## Kom igång

Du behöver .NET 10 SDK.

```bash
dotnet build
dotnet test
```

`dotnet test` visar noll tester tills du skrivit dina egna.

Rör inte koden i `BokningsHanterare.cs` innan du har ett säkerhetsnät.

## Steg 1: Pelles kod (lektion 2)

Fjällstugan hyr ut stugor. Systemet fungerar, kunderna betalar, och ingen har klagat. Pelle har slutat. Uppgiften: **lägg till barnrabatt**. Här är metoden som måste ändras:

```csharp
public class BokningsHanterare
{
    public static List<string> bokningar = new List<string>();

    public decimal Boka(string n, DateTime d, int a, int t, bool f)
    {
        decimal tot = 0;
        for (int i = 0; i < a; i++)
        {
            decimal p = 0;
            if (t == 1) p = 895;
            else if (t == 2) p = 1295;
            else if (t == 3) p = 2450;

            var dag = d.AddDays(i);
            if (dag.DayOfWeek == DayOfWeek.Friday || dag.DayOfWeek == DayOfWeek.Saturday)
                p = p * 1.25m;
            tot += p;
        }
        if (a >= 7) tot = tot * 0.9m; // veckorabatt
        if (f) tot = tot - 150;
        bokningar.Add(n + ";" + d.ToShortDateString() + ";" + a + ";" + tot);
        Console.WriteLine("Bokat: " + n + " " + tot + " kr");
        return tot;
    }
}
```

Hur lång tid tog det innan du förstod vad `f` betyder? (Pelle menade "stammis". Det står ingenstans.) Smell-jakten och prioriteringen finns i [lektion 2](../../notes/02_vad_kostar_dalig_kod.md#smell-jakt).

## Steg 2: Projektet (lektion 3)

Så här skapades lösningen. Du behöver inte göra det igen, det är redan gjort här.

```bash
dotnet new sln -n Fjallstugan
dotnet new classlib -n Fjallstugan
dotnet new xunit -n Fjallstugan.Tests
dotnet sln add Fjallstugan Fjallstugan.Tests
dotnet add Fjallstugan.Tests reference Fjallstugan
```

## Steg 3: Nätet

Karakteriseringstester låser vad koden **gör** i dag, inte vad den borde göra. Lägg dem i `Fjallstugan.Tests/BookingCharacterizationTests.cs`:

```csharp
public class BookingCharacterizationTests
{
    [Theory]
    [InlineData("2026-12-07", 2, 1, false, 1790.00)]   // mån–tis, standardrum
    [InlineData("2026-12-11", 2, 1, false, 2237.50)]   // fre–lör, helgtillägg båda nätterna
    [InlineData("2026-12-07", 7, 2, false, 8741.25)]   // en vecka, veckorabatt
    [InlineData("2026-12-07", 7, 2, true, 8591.25)]    // en vecka, veckorabatt + stammis
    [InlineData("2026-12-07", 0, 1, true, -150.00)]    // 0 nätter, stammis: negativt pris!
    public void Boka_ReturnsSamePriceAsBefore(string checkIn, int nights, int roomType, bool isRegular, double expected)
    {
        var handler = new BokningsHanterare();

        var price = handler.Boka("Test", DateTime.Parse(checkIn), nights, roomType, isRegular);

        Assert.Equal((decimal)expected, price);
    }
}
```

`string` och `double` används för att attribut i C# inte kan ta `decimal` eller `DateTime`.

```
Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
```

Fem gröna. Vi vet inte om priserna är *rätt*. Vi vet att de är *samma som i går*.

## Steg 4: Refaktorering med nät under

En typ per fil. Först rumstyperna, i `Fjallstugan/RoomType.cs`. Värdena måste matcha Pelles `int t`:

```csharp
public enum RoomType
{
    Standard = 1,
    Family = 2,
    Suite = 3
}
```

Sedan prisberäkningen, i `Fjallstugan/PriceCalculator.cs`. Titta på ordningen på rabatterna längst ned:

```csharp
public class PriceCalculator
{
    private const decimal WeekendSurcharge = 1.25m;
    private const decimal WeeklyDiscount = 0.9m;
    private const int NightsForWeeklyDiscount = 7;
    private const decimal RegularCustomerDiscount = 150m;

    public decimal Calculate(RoomType roomType, DateTime checkIn, int nights, bool isRegularCustomer)
    {
        decimal total = 0;
        for (int night = 0; night < nights; night++)
        {
            total += PriceForNight(roomType, checkIn.AddDays(night));
        }

        // "Snyggare" att ta alla kundrabatter först ... eller?
        if (isRegularCustomer) total -= RegularCustomerDiscount;
        if (nights >= NightsForWeeklyDiscount) total *= WeeklyDiscount;

        return total;
    }

    private static decimal PriceForNight(RoomType roomType, DateTime date)
    {
        decimal price = BasePrice(roomType);
        return IsWeekendNight(date) ? price * WeekendSurcharge : price;
    }

    private static decimal BasePrice(RoomType roomType) => roomType switch
    {
        RoomType.Standard => 895m,
        RoomType.Family => 1295m,
        RoomType.Suite => 2450m,
        _ => 0m // samma som Pelles kod: okänd rumstyp kostar ingenting
    };

    private static bool IsWeekendNight(DateTime date) =>
        date.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
}
```

`Boka` frågar nu `PriceCalculator` i stället för att räkna själv. Signaturen är densamma, eftersom resten av systemet använder den:

```csharp
public class BokningsHanterare
{
    public static List<string> bokningar = new List<string>();
    private readonly PriceCalculator priceCalculator = new PriceCalculator();

    public decimal Boka(string n, DateTime d, int a, int t, bool f)
    {
        decimal tot = priceCalculator.Calculate((RoomType)t, d, a, f);
        bokningar.Add(n + ";" + d.ToShortDateString() + ";" + a + ";" + tot);
        Console.WriteLine("Bokat: " + n + " " + tot + " kr");
        return tot;
    }
}
```

## Steg 5: Rött

```
Failed  Boka_ReturnsSamePriceAsBefore(checkIn: "2026-12-07", nights: 7, roomType: 2, isRegular: True, expected: 8591,25)
   Assert.Equal() Failure: Values differ
   Expected: 8591,25
   Actual:   8606,250
```

Femton kronor.

| Ordning | Uträkning | Pris |
|---|---|---|
| Pelles | 9 712,50 × 0,9 − 150 | **8 591,25** |
| "Snyggare" | (9 712,50 − 150) × 0,9 | 8 606,25 |

**Ordningen på rabatterna är affärslogik.** Den stod bara i koden. Testet visste det.

## Steg 6: Grönt igen

Byt plats på de två raderna i `PriceCalculator.Calculate`, och skriv varför:

```csharp
        // Ordningen är affärslogik: veckorabatten räknas före stammisrabatten
        if (nights >= NightsForWeeklyDiscount) total *= WeeklyDiscount;
        if (isRegularCustomer) total -= RegularCustomerDiscount;
```

```
Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
```

*Nu* är refaktoreringen klar.

## Steg 7: Hitta fler kantfall

Lägg till fler rader i `InlineData`. Skriv ner vad koden **gör**, och markera det som ser fel ut med en kommentar.

- 🟢 Incheckning på en **söndag**, två nätter. Är söndag helg i Pelles kod?
- 🟢 **Sex** nätter mot **sju**. Var går gränsen för veckorabatten?
- 🟡 Rumstyp **4**, som inte finns.
- 🟡 **Negativt** antal nätter.
- 🔴 Kör testerna med engelska språkinställningar. Händer något med `DateTime.Parse`? Med `ToShortDateString` i `Boka`?

<details>
<summary>Lösningsförslag</summary>

```csharp
    [InlineData("2026-12-06", 2, 1, false, 1790.00)]   // sön–mån: söndag är INTE helg hos Pelle
    [InlineData("2026-12-07", 6, 1, false, 5817.50)]   // 6 nätter: ingen veckorabatt
    [InlineData("2026-12-07", 2, 4, false, 0.00)]      // rumstyp 4 finns inte: gratis!
    [InlineData("2026-12-07", -3, 1, false, 0.00)]     // negativa nätter: loopen körs aldrig
    [InlineData("2026-12-07", -3, 1, true, -150.00)]   // ... och stammisen får pengar tillbaka
```

Förklaringarna, och svaret om språkinställningar, finns i [lektion 3](../../notes/03_sakerhetsnat_med_tester.md#hitta-fler-kantfall).

</details>

## Vad händer sedan?

Nästa vecka läggs barnrabatten till, på *ett* ställe: i `PriceCalculator`, som nu går att testa utan att spara bokningar eller skriva till konsolen.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
