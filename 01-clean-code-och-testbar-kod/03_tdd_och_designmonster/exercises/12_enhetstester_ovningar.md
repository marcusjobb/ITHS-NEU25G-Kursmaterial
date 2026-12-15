# Tester som håller: övningar

Gummiankshopen, [`duckshop_tdd`](../examples/duckshop_tdd/), och läsmaterialet [12_enhetstester_fran_grunden.md](../notes/12_enhetstester_fran_grunden.md). Börja på 🟢. Gult och rött är extra, för dig som vill mer.

> Du behöver ingen lärare. Allt står här. Har du löst något annorlunda än lösningsförslaget är det inte fel: huvudsaken är att testerna är gröna och att namnet berättar vad som testas.

---

## 🟢 1. Kör täckningen

Kör `dotnet test --collect:"XPlat Code Coverage"` i `duckshop_tdd` och öppna `coverage.cobertura.xml` under `TestResults/`. Vilken `line-rate` har hela projektet?

<details>
<summary>Lösningsförslag</summary>

Siffran varierar med vilka tester som körs. Poängen: du hittar siffran och kan läsa av den. Leta också efter klasser med lågt värde. En klass på 0 är ett ställe ingen testat.

</details>

## 🟢 2. Lögnaren

Kör bara lögntestet: `dotnet test --filter "FullyQualifiedName~CoverageLiar" --collect:"XPlat Code Coverage"`. Vad blir `line-rate` nu? Hur många `Assert` finns i testet?

<details>
<summary>Lösningsförslag</summary>

Ungefär 0,98, med noll `Assert`. Testet kör koden men kontrollerar ingenting. Täckning säger vad som kördes, inte vad som kontrollerades.

</details>

## 🟢 3. Ett eget test för kundvagnen

Skriv ett test som visar att en tom kundvagn har vikten 0 gram. Följ AAA och namnge med `Metod_Läge_FörväntatResultat`.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void TotalWeightGrams_EmptyCart_IsZero()
{
    var cart = new Cart();

    Assert.Equal(0, cart.TotalWeightGrams);
}
```

Här är Act och Assert nästan sammanslagna, och det är okej när testet är så litet. Blanka rader behövs mest när något förbereds.

</details>

## 🟢 4. Rätta namnen

Vad säger de här namnen inte? Skriv om dem.

```csharp
public void CartWorks()
public void Test2()
public void ShippingTest()
```

<details>
<summary>Lösningsförslag</summary>

- `CartWorks` → `Add_SameDuckTwice_MergesIntoOneLine`
- `Test2` → `Remove_DuckNotInTheCart_ReturnsFalse`
- `ShippingTest` → `Calculate_HeavyButOver500_IsStillFree`

Dina namn behöver inte vara exakt så. Någon som ser ett rött namn ska veta vad som gick sönder utan att öppna filen.

</details>

## 🟢 5. Testa gränsen

Portot för 500 gram är 39 kr och för 501 gram 69 kr. Skriv en `[Theory]` med 499, 500 och 501 gram. Förutsäg först vilka som kostar 39.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Theory]
[InlineData(499, 39)]
[InlineData(500, 39)]    // precis på gränsen
[InlineData(501, 69)]
public void Calculate_AroundFiveHundredGrams_PicksTheRightBand(int weightGrams, int expected)
{
    decimal cost = new ShippingCalculator().Calculate(weightGrams, subtotal: 100m);

    Assert.Equal((decimal)expected, cost);
}
```

499 och 500 kostar 39, 501 kostar 69. Felen bor vid 500 och 501.

</details>

---

## 🟡 6. Vad är fel på testet?

Det här testet är grönt, men dåligt på tre sätt. Hitta dem.

```csharp
public class BadTests
{
    private static Cart cart = new();

    [Fact]
    public void Test()
    {
        cart.Add(Ducks.Classic);
        cart.Add(Ducks.Pirate, 6);

        Assert.Equal(49m, cart.Subtotal);
        Assert.True(new ShippingCalculator().Calculate(100, 100m) == 39m);
    }
}
```

<details>
<summary>Lösningsförslag</summary>

1. **Namnet** `Test` säger ingenting.
2. **`static` kundvagn:** delas mellan alla tester. Lägger ett annat test något i den blir summan fel här, av skäl som inte har med koden att göra. Skapa en ny kundvagn i varje test.
3. **Flera saker i samma test:** kundvagn och porto, och dessutom `Add(Ducks.Pirate, 6)` som ska kasta (max 5), så testet går rött på rad två och aldrig kommer till portot. Dela upp.

Den fjärde: `Assert.True(x == y)` ger ett dåligt felmeddelande ("Expected true"). Använd `Assert.Equal(39m, ...)`, så ser du vad som blev fel.

</details>

## 🟡 7. Pyramiden: vilken nivå?

Enhetstest, integrationstest eller webbläsartest?

1. `DiscountCalculator.Calculate` med en kupong och ett datum.
2. Spara en beställning i en riktig databas och läs tillbaka den.
3. Öppna webbshopen i en webbläsare, lägg en anka i vagnen och betala.
4. `Cart.Add` fem gånger med samma anka.
5. Starta API:t, anropa `POST /orders` och kontrollera att raden finns i databasen.

<details>
<summary>Lösningsförslag</summary>

1. Enhetstest.
2. Integrationstest (kräver databas).
3. Webbläsartest (hela flödet via gränssnittet).
4. Enhetstest.
5. Integrationstest (API och databas).

Gränserna är flytande. Det viktiga är att du kan motivera.

</details>

## 🟡 8. Ett test som inte speglar koden

Det här testet är grönt men dåligt:

```csharp
Assert.Equal(cart.Items[0].Product.Price * cart.Items[0].Quantity, cart.Subtotal);
```

Varför? Skriv om det.

<details>
<summary>Lösningsförslag</summary>

Testet räknar ut det förväntade svaret *på samma sätt som koden*. Är formeln fel i koden är den fel i testet också, och båda är gröna. Skriv i stället det förväntade svaret som ett tal du räknat själv:

```csharp
Assert.Equal(147m, cart.Subtotal);   // 3 × 49 kr
```

Testa vad kunden vill, inte hur koden räknar.

</details>

---

## 🔴 9. Överlevande mutanter

Ändra koden en sak i taget, kör `dotnet test`, ändra tillbaka. Fyll i tabellen: blir något test rött?

| Fil | Ändra | Rött? |
|---|---|---|
| `CartItem.cs` | `Product.Price * Quantity` till `Product.Price` | ? |
| `ShippingCalculator.cs` | `subtotal >= FreeShippingFrom` till `subtotal > FreeShippingFrom` | ? |
| `DiscountCalculator.cs` | `today > coupon.ExpiresOn` till `today >= coupon.ExpiresOn` | ? |
| `Cart.cs` | `newQuantity > MaxPerProduct` till `newQuantity >= MaxPerProduct` | ? |

Hittar du en mutant som överlever: skriv testet som dödar den.

<details>
<summary>Lösningsförslag</summary>

Tre av fyra blir röda. **Den första överlever**: alla tester går igenom fastän kundvagnen glömt multiplicera med antalet. Inget test köper mer än en av samma anka och kontrollerar summan.

Testet som dödar den:

```csharp
[Fact]
public void Subtotal_ThreeOfTheSameDuck_MultipliesByQuantity()
{
    var cart = new Cart();

    cart.Add(Ducks.Classic, 3);

    Assert.Equal(147m, cart.Subtotal);
}
```

Kör om mutationen: nu är testet rött. Mutanten är död.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
