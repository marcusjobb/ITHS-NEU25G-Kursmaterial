# Lektion 3: Säkerhetsnät

I torsdags hittade ni en hel hög smells i Pelles `Boka`. Frågan som hängde kvar var: *hur vet du att du inte har förstört något när du städar?*

Svaret är tester. Men inte vilka tester som helst.

## Legacy code är kod utan tester

> "Legacy code is simply code without tests."
>
> Michael Feathers, *Working Effectively with Legacy Code* (2004)

Lägg märke till vad Feathers *inte* säger. Legacy betyder inte gammal kod, och inte ful kod. Det betyder kod som du inte kan ändra med trygghet. Med den definitionen kan kod du skrev i förra veckan vara legacy. Med tester kan kod från 2014 vara helt okej att jobba i.

Pelles kod har inga tester. Alltså börjar vi där.

## Karakteriseringstester

Ett vanligt enhetstest frågar: **gör koden rätt?** Då måste du veta vad "rätt" är.

Ett karakteriseringstest (characterization test, ett begrepp från Feathers bok) frågar något annat: **gör koden samma sak som förut?** Du behöver inte veta vad som är rätt. Du behöver bara ta reda på vad koden gör i dag, och skriva ner det.

Receptet:

1. Anropa koden med ett känt indata.
2. Skriv ner vad den *faktiskt* svarar, även om det ser fel ut.
3. Nu har du ett nät. Refaktorera. Blir något rött har du ändrat beteende.

## Projektet

Två projekt i samma lösning: Pelles kod i ett klassbibliotek, testerna i ett xUnit-projekt.

```bash
dotnet new sln -n Fjallstugan
dotnet new classlib -n Fjallstugan
dotnet new xunit -n Fjallstugan.Tests
dotnet sln add Fjallstugan Fjallstugan.Tests
dotnet add Fjallstugan.Tests reference Fjallstugan
```

Ta bort `Class1.cs` och `UnitTest1.cs`, och lägg Pelles kod i `Fjallstugan/BokningsHanterare.cs`. Koden står i [lektion 2](02_vad_kostar_dalig_kod.md#fjällstugans-bokningssystem).

## Nätet

Testerna ligger i `Fjallstugan.Tests/BookingCharacterizationTests.cs`:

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

Två saker att lägga märke till:

- **Varför `string` och `double`?** Attribut i C# kan bara ta konstanter av vissa typer. `decimal` och `DateTime` är inte bland dem. Därför skickar vi in datumet som text och priset som `double`, och gör om dem i testet. Alla priser här går att skriva exakt som `double`, så omvandlingen är säker. För belopp som inte går det finns `[MemberData]`.
- **Den sista raden är inte ett misstag.** Ett pris på −150 kr ser fel ut. Men det är vad koden gör, och det är det vi låser.

```
Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
```

Fem gröna. Vi vet inte om priserna är *rätt*. Vi vet att de är *samma som i går*. Det räcker för att våga börja.

## Refaktorering med nät under

Nu bryter vi ut prisberäkningen ur `Boka`. Målet är att barnrabatten senare ska kunna läggas till på *ett* ställe, i kod som går att testa utan att spara bokningar eller skriva till konsolen.

En typ per fil, som vanligt i den här kursen. Först rumstyperna, i `Fjallstugan/RoomType.cs`:

```csharp
public enum RoomType
{
    Standard = 1,
    Family = 2,
    Suite = 3
}
```

Värdena 1, 2 och 3 är satta med avsikt. De måste matcha Pelles `int t`, annars ändrar vi beteende.

Sedan prisberäkningen, i `Fjallstugan/PriceCalculator.cs`. Lägg märke till ordningen på rabatterna längst ned:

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

`Boka` blir kortare. Den räknar inte längre själv, utan frågar `PriceCalculator`. Signaturen rör vi inte än, för den används av resten av systemet:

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

Kör testerna.

```
Failed  Boka_ReturnsSamePriceAsBefore(checkIn: "2026-12-07", nights: 7, roomType: 2, isRegular: True, expected: 8591,25)
   Assert.Equal() Failure: Values differ
   Expected: 8591,25
   Actual:   8606,250
```

Femton kronor. Ingen hade märkt det i en code review, för koden ser *bättre* ut. Ingen kund hade ringt, för priset är rimligt. Revisorn hade kanske hittat det om ett år.

| Ordning | Uträkning | Pris |
|---|---|---|
| Pelles | 9 712,50 × 0,9 − 150 | **8 591,25** |
| "Snyggare" | (9 712,50 − 150) × 0,9 | 8 606,25 |

**Ordningen på rabatterna är affärslogik.** Den stod inte i någon dokumentation, inte i något ärende, bara i koden. Testet visste det. Vi gjorde det inte.

Rättningen är två rader och en kommentar som förklarar varför:

```csharp
        // Ordningen är affärslogik: veckorabatten räknas före stammisrabatten
        if (nights >= NightsForWeeklyDiscount) total *= WeeklyDiscount;
        if (isRegularCustomer) total -= RegularCustomerDiscount;
```

```
Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
```

Grönt igen. *Nu* är refaktoreringen klar.

## Hitta fler kantfall

Fem rader är ett tunt nät. Lägg till fler rader i `InlineData` och skriv ner vad koden **gör**, inte vad den borde göra. Markera det som ser fel ut med en kommentar.

- 🟢 Incheckning på en **söndag**, två nätter. Är söndag helg i Pelles kod?
- 🟢 **Sex** nätter mot **sju**. Var går gränsen för veckorabatten?
- 🟡 Rumstyp **4**, som inte finns.
- 🟡 **Negativt** antal nätter.
- 🔴 Kör testerna på en dator med engelska språkinställningar. Händer något med `DateTime.Parse`? Med `ToShortDateString` i `Boka`?

<details>
<summary>Lösningsförslag</summary>

```csharp
    [InlineData("2026-12-06", 2, 1, false, 1790.00)]   // sön–mån: söndag är INTE helg hos Pelle
    [InlineData("2026-12-07", 6, 1, false, 5817.50)]   // 6 nätter: ingen veckorabatt
    [InlineData("2026-12-07", 2, 4, false, 0.00)]      // rumstyp 4 finns inte: gratis!
    [InlineData("2026-12-07", -3, 1, false, 0.00)]     // negativa nätter: loopen körs aldrig
    [InlineData("2026-12-07", -3, 1, true, -150.00)]   // ... och stammisen får pengar tillbaka
```

Sex nätter från måndag 7 december: fyra vardagar (4 × 895 = 3 580) och fredag + lördag (2 × 1 118,75 = 2 237,50). Summa 5 817,50.

**Språkinställningar:** `DateTime.Parse("2026-12-07")` fungerar i alla kulturer, eftersom formatet är ISO 8601. `ToShortDateString()` ger däremot olika text beroende på datorn (`2026-12-07` på svenska, `12/7/2026` på amerikansk engelska). Bokningslistan kan alltså se olika ut beroende på vilken server den körs på. Påminner det om något från torsdagen?

Har ni hittat andra kantfall är de lika värdefulla. Varje rad är en sak ni vet om systemet som ni inte visste i går.

</details>

## −150 kr: bugg eller feature?

En stammis som bokar 0 nätter får −150 kr. Det är nästan säkert en bugg. Men:

- **Rätta det inte i samma commit som refaktoreringen.** En refaktorering ändrar struktur, inte beteende. En buggfix ändrar beteende. Blandar du dem kan ingen, inte ens du om en månad, se vilket som orsakade vad.
- **Rätta det med ett test som först är rött.** Ändra `-150.00` till det pris ni *vill* ha, se testet bli rött, rätta koden, se det bli grönt. Då har ni gått från "så här gör koden" till "så här ska koden göra".
- **Fråga innan du rättar.** Kan något annat förlita sig på beteendet? En rapport, en integration, en kund som har lärt sig ett trick? I Pelles system är svaret troligen nej. På din nästa LIA-plats kanske inte.

## Frågor att fundera på

- Vad är skillnaden mellan ett karakteriseringstest och ett vanligt enhetstest?
- Varför ska refaktorering och buggfix vara separata commits?
- Testerna anropar `Boka`, som också skriver till en statisk lista. Vad händer med den listan när testerna körs? Varför är det ett problem, och varför låter vi det vara just nu?
- På din LIA: fanns det kod som alla var rädda för att röra? Vad hade behövts för att våga?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
