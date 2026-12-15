# Läxa onsdag: julrea och presentinslagning

Gummiankshopen har två nya önskemål inför julen. Kunden skrev ett mejl och gick ut i snön:

> *"Julrea är 26 december till och med 6 januari. Och så vill vi erbjuda presentinslagning: 25 kronor per anka, men aldrig mer än 100 kronor per beställning."*

Det blir din tur att bygga det. Du har tisdagens [anteckningar](../notes/12_enhetstester_fran_grunden.md) och [TDD-anteckningar](../notes/13_tdd_red_green_refactor.md). Ingen lärare behövs. Börja på 🟢.

> Du får lösa det annorlunda än lösningsförslaget. Huvudsaken är att testerna är gröna.

---

## 🟢 1. Testa julrean

Klassen finns redan. Lägg den i `DuckShop`, en typ per fil, och skriv ett `[Fact]` som visar att nyårsafton är rea.

```csharp
public sealed class SalePeriod
{
    // Julrea: 26 december till och med 6 januari (båda dagarna inkluderade)
    public bool IsActive(DateOnly date)
    {
        bool lateDecember = date.Month == 12 && date.Day >= 26;
        bool earlyJanuary = date.Month == 1 && date.Day <= 6;
        return lateDecember || earlyJanuary;
    }
}
```

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void IsActive_NewYearsEve_IsTrue()
{
    var sale = new SalePeriod();

    bool result = sale.IsActive(new DateOnly(2026, 12, 31));

    Assert.True(result);
}
```

</details>

## 🟢 2. Gränserna

Slå ihop till en `[Theory]` som testar 25 dec, 26 dec, 6 jan, 7 jan och en dag i juli.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Theory]
[InlineData(2026, 12, 25, false)]
[InlineData(2026, 12, 26, true)]   // första dagen
[InlineData(2027, 1, 6, true)]     // sista dagen
[InlineData(2027, 1, 7, false)]
[InlineData(2026, 7, 1, false)]
public void IsActive_AroundTheEdges_IsCorrect(int year, int month, int day, bool expected)
{
    var sale = new SalePeriod();

    bool result = sale.IsActive(new DateOnly(year, month, day));

    Assert.Equal(expected, result);
}
```

</details>

## 🟢 3. Låt en mutant dö

Ändra `>= 26` till `> 26` i koden. Vilket test går rött? Vad säger det om dina testfall?

<details>
<summary>Lösningsförslag</summary>

Raden för 26 december går rött. Utan den hade ändringen inte upptäckts: en överlevande mutant. Det är gränsvärden som dödar mutanter.

</details>

## 🟢 4. Ge testerna bra namn

Kan någon som bara ser ett rött namn förstå vad som gick sönder? Skriv om det sämsta namnet i dina tester.

<details>
<summary>Lösningsförslag</summary>

Ett bra namn har tre delar: vad som testas, i vilket läge, och vad som förväntas. Exempel: `IsActive_NewYearsEve_IsTrue`.

</details>

---

## 🟡 5. Presentinslagningen med TDD

Bygg klassen `GiftWrap` med **TDD**: börja med en testlista, sedan ett test i taget, rött, grönt, refaktor. Reglerna:

- 25 kr per anka.
- Aldrig mer än 100 kr per beställning.
- Antal ankor under 1 är ett fel.

Skriv ner i vilken ordning du gjorde reglerna.

<details>
<summary>Lösningsförslag</summary>

En möjlig testlista och ordning: (1) 1 anka ger 25 (fake it: `=> 25m`), (2) 3 ankor ger 75 (triangulering, formeln), (3) 4 ankor ger 100, (4) 5 ankor ger 100 (taket), (5) 0 ankor kastar.

```csharp
public sealed class GiftWrap
{
    private const decimal FeePerDuck = 25m;
    private const decimal MaxFee = 100m;

    public decimal Fee(int ducks)
    {
        if (ducks < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(ducks), ducks, "Minst en anka.");
        }

        return Math.Min(ducks * FeePerDuck, MaxFee);
    }
}
```

Din ordning kan vara en annan. Det viktiga är att varje test var rött först.

</details>

## 🔴 6. Hitta mutanterna

Ändra tre saker i din `GiftWrap` (till exempel `25m`, `100m` och `< 1`) och kör testerna efter varje ändring. Överlever någon? Skriv testet som dödar den.

<details>
<summary>Lösningsförslag</summary>

Det beror på dina tester. Vanligast är att `ducks < 1` ändrat till `ducks < 0` överlever, om du inte testat just 0 ankor. Testet som dödar den:

```csharp
[Fact]
public void Fee_ZeroDucks_Throws()
{
    Assert.Throws<ArgumentOutOfRangeException>(() => new GiftWrap().Fee(0));
}
```

Likaså överlever `100m` ändrat till `101m` om du bara testar 5 ankor. Testa precis på taket (4 ankor ger 100) och över (5 ankor ger 100).

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
