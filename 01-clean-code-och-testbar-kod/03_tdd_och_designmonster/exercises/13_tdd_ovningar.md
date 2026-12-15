# TDD i par: övningar

[13_tdd_red_green_refactor.md](../notes/13_tdd_red_green_refactor.md) och [`duckshop_tdd`](../examples/duckshop_tdd/). Börja på 🟢. Gult och rött är extra.

> Du behöver ingen lärare. Gör ett test i taget, och kör testerna mellan varje steg. Har du löst det annorlunda än lösningsförslaget är det inte fel.

---

## 🟢 1. Testlista för portot

Utan att skriva kod: skriv en testlista (5 till 7 rader) för portoreglerna: under 500 g, upp till 2 000 g, över, fri frakt från 500 kr, ogiltig vikt. Vilket test tar du först och varför?

<details>
<summary>Lösningsförslag</summary>

Exempel: 100 g ger 39 · 500 g ger 39 · 501 g ger 69 · 2 001 g ger 129 · köp på 500 kr ger 0 · 0 g kastar.

Börja med det enklaste scenariot, 100 g som ger 39. Det går att fejka (`=> 39m`) och leder naturligt till nästa. Gränserna (500 och 501) kommer sedan och tvingar fram `if`-satserna.

</details>

## 🟢 2. Vilket steg är det?

Skriv R (red), G (green) eller B (refactor) för varje rad:

1. Du döper om `500m` till `FreeShippingFrom`. Testerna är gröna före och efter.
2. Du skriver ett test för 501 gram. Det kompilerar och går rött.
3. Du skriver `return 39m;` för att få första testet grönt.
4. Du lägger till `weightGrams <= 500 ? 39m : 69m` för att 501-testet ska bli grönt.
5. Du slår ihop tre `Fact` till en `Theory`.

<details>
<summary>Lösningsförslag</summary>

1. B · 2. R · 3. G · 4. G · 5. B

Regeln: ändrar du *beteende* är det red eller green. Ändrar du bara *form* med gröna tester är det refactor.

</details>

## 🟢 3. Fake it

Testet är rött. Vad är den *minsta* koden som gör det grönt? (Ja, minsta. Det får se dumt ut.)

```csharp
[Fact]
public void Calculate_LightParcel_Costs39()
{
    Assert.Equal(39m, new ShippingCalculator().Calculate(100, 100m));
}
```

<details>
<summary>Lösningsförslag</summary>

```csharp
public decimal Calculate(int weightGrams, decimal subtotal) => 39m;
```

*Fake it till you make it.* Nästa test (501 gram ger 69) tvingar bort fusket. Det är triangulering.

</details>

## 🟢 4. Lönar sig TDD här?

Motivera med en mening:

1. Kuponglogiken: procent, minsta köp, sista dag.
2. Du provar dig fram med hur kundvagnen ska se ut på skärmen i Blazor.
3. Ett skript som körs en gång för att importera gamla ankor från en CSV.
4. En kund klagar på att kupongen inte funkade på sista dagen.

<details>
<summary>Lösningsförslag</summary>

1. Ja. Tydliga regler, lätta att formulera som test.
2. Nej, det är visuellt och utforskande. Skissa först.
3. Troligen nej, det är ett engångsskript. Men har skriptet en farlig uträkning kan det vara värt ett test på just den.
4. **Ja, och det är en av de bästa användningarna**: skriv först ett test som återskapar buggen (rött), fixa (grönt).

Svaren kan nyanseras. Diskutera gärna.

</details>

---

## 🟡 5. Kata i par: rabattkupongen

Ping-pong: en skriver testet, den andra koden, byt efter varje varv. Börja med en gemensam **testlista**. Bygg `DiscountCalculator.Calculate(Coupon coupon, decimal subtotal, DateOnly today)` med TDD. Reglerna, en i taget:

1. Kupongens procent av varorna (10 procent av 400 ger 40).
2. Under minsta köp ger 0.
3. Sista giltighetsdagen gäller fortfarande, dagen efter ger 0.
4. Avrundning till hela kronor, halvor uppåt (205 kr och 10 procent ger 21).

Titta inte i `DiscountCalculator.cs` förrän ni är klara.

<details>
<summary>Lösningsförslag</summary>

```csharp
public sealed record Coupon(string Code, int Percent, decimal MinimumOrder, DateOnly ExpiresOn);

public sealed class DiscountCalculator
{
    public decimal Calculate(Coupon coupon, decimal subtotal, DateOnly today)
    {
        if (today > coupon.ExpiresOn || subtotal < coupon.MinimumOrder)
        {
            return 0m;
        }

        return Math.Round(subtotal * coupon.Percent / 100m, 0, MidpointRounding.AwayFromZero);
    }
}
```

Efter regel 1 hade ni troligen bara `subtotal * coupon.Percent / 100m`. Det är rätt. Reglerna fyller på en i taget. `Math.Round` utan `AwayFromZero` avrundar 20,5 till 20 (närmaste jämna), och därför behöver regel 4 ett eget test.

</details>

## 🟡 6. Nytt krav: tak på rabatten

Kunden: *"Ingen kupong ska ge mer än 100 kronor i rabatt."* Bygg det med TDD i `DiscountCalculator`. Vilket är ditt första test?

<details>
<summary>Lösningsförslag</summary>

Första testet: ett köp där rabatten blir över 100 kr. 10 procent av 1 500 kr blir 150, men ska bli 100. Och ett test strax under taket (10 procent av 900 blir 90) så att gränsen bevisas.

```csharp
[Theory]
[InlineData(900, 90)]
[InlineData(1000, 100)]    // precis på taket
[InlineData(1500, 100)]    // över taket
public void Calculate_BigOrder_NeverGivesMoreThan100(int subtotal, int expected)
{
    var coupon = new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31));

    decimal discount = new DiscountCalculator().Calculate(coupon, subtotal, new DateOnly(2026, 12, 17));

    Assert.Equal((decimal)expected, discount);
}
```

```csharp
private const decimal MaxDiscount = 100m;

// sista raden i Calculate:
decimal discount = Math.Round(subtotal * coupon.Percent / 100m, 0, MidpointRounding.AwayFromZero);
return Math.Min(discount, MaxDiscount);
```

</details>

---

## 🔴 7. Buggen först

En kollega "förenklade" kupongkoden och ändrade `today > coupon.ExpiresOn` till `today >= coupon.ExpiresOn`. Kunder som handlar på sista dagen får ingen rabatt. Låtsas att inget test täckte det fallet.

Gör så här, i den här ordningen:

1. Skriv ett test som återskapar buggen. Se det rött.
2. Fixa koden.
3. Se testet grönt.

Vad hade hänt om du fixat först?

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void Calculate_OnTheLastDay_StillGivesTheDiscount()
{
    var coupon = new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31));

    decimal discount = new DiscountCalculator().Calculate(coupon, 400m, new DateOnly(2026, 12, 31));

    Assert.Equal(40m, discount);
}
```

Med `>=` i koden är testet rött: det visar att testet fångar buggen. Fixa till `>` och det blir grönt.

Hade du fixat först och skrivit testet efteråt hade du aldrig sett det rött, och då vet du inte om det hade fångat buggen. Det är därför ordningen spelar roll.

I det färdiga projektet finns redan ett sådant test (`Calculate_AroundExpiry_IsValidThroughTheLastDay`), och därför upptäcks mutationen i lektion 8. Ändra koden och se själv.

</details>

## 🔴 8. Rött av rätt skäl

Det här testet ska visa att en kupong som gått ut ger 0, men det går rött av fel skäl. Varför?

```csharp
var coupon = new Coupon("GAMMAL", 10, 200m, new DateOnly(2026, 12, 31));
decimal discount = new DiscountCalculator().Calculate(coupon, 100m, new DateOnly(2027, 1, 5));
Assert.Equal(0m, discount);
```

<details>
<summary>Lösningsförslag</summary>

Köpet är 100 kr och minsta köp är 200 kr. Rabatten blir alltså 0 av *två* skäl: kupongen är utgången *och* köpet är för litet. Testet är grönt även om kontrollen av utgångsdatum saknas helt.

Fixen: ändra en sak i taget. Använd ett köp över minimum (`400m`) så att det bara är datumet som avgör.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
