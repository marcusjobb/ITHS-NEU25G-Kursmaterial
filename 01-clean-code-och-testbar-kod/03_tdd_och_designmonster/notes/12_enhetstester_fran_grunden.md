# Tester som håller: från läxan till riktiga tester

I förra veckans läxa skrev du dina första enhetstester. Du satte upp xUnit, skrev `[Fact]` och `[Theory]`, och några av er körde TDD på pepparkaksbageriet. Idag tar vi nästa steg: **vad skiljer ett test som håller från ett som bara ser ut att göra det?**

Vi byter också bana. Fjällstugan har fått vila. Vi bygger **Blazor-webbshopen för begagnade gummiankor**: kundvagnen, portot och rabattkupongerna. Det är samma problem som i alla webbshoppar, med roligare produkter.

Blazor-sidan själv är tunn. All uträkning ligger i ett vanligt klassbibliotek, `DuckShop`, så att den går att testa utan webb, databas eller webbläsare. Det är hela poängen med att dela upp (SRP, ni minns).

## Butiken i korthet

| Regel | Värde |
|---|---|
| Max antal av samma anka | 5 (de är begagnade) |
| Frakt | upp till 500 g: 39 kr, upp till 2 000 g: 69 kr, över: 129 kr |
| Fri frakt | från 500 kr i varor |
| Kupong | procent av varorna, minsta köp, giltig till och med sista dagen |

Sortimentet vi testar mot:

```csharp
internal static class Ducks
{
    public static readonly Product Classic = new("Klassisk gul anka", 49m, 120);
    public static readonly Product Pirate = new("Piratanka", 89m, 150);
    public static readonly Product Giant = new("Gigantanka (lätt skadad)", 349m, 1800);
    public static readonly Product RareSanta = new("Sällsynt tomteanka 1987", 1200m, 300);
}
```

Att samla testdata på ett ställe är en vana värd att skaffa. Då behöver varje test inte uppfinna sin egen anka, och när en prisändring kommer ändrar du på ett ställe.

## Testtäckningens lögn

Först en sak som ni troligen sett en siffra på utan att veta vad den betyder: **code coverage** (testtäckning). Den visar hur stor del av koden som *kördes* när testerna gick.

Här är ett enda test. Läs det noga:

```csharp
[Fact]
public void RunsEverythingAndChecksNothing()
{
    var cart = new Cart();
    cart.Add(Ducks.Classic, 2);
    cart.Add(Ducks.Giant);
    cart.Remove(Ducks.Giant);
    _ = cart.Subtotal;

    var shipping = new ShippingCalculator();
    shipping.Calculate(100, 100m);
    shipping.Calculate(3000, 100m);

    // ... och så vidare
}
```

Det finns inte en enda `Assert`. Det kan aldrig bli rött, om inte koden kraschar. Kör det med täckning:

```bash
dotnet test --filter "FullyQualifiedName~CoverageLiar" --collect:"XPlat Code Coverage"
```

Resultat när vi körde det (`coverage.cobertura.xml`):

```
line-rate="0.9795"   branch-rate="1"
```

98 procent av raderna och 100 procent av grenarna, från ett test som inte kontrollerar något. Täckning mäter **vad som kördes**, inte **vad som kontrollerades**.

Det betyder inte att täckning är värdelöst. Den är en karta över det du *aldrig* testat: står en metod på 0 procent vet du att ingen tittar på den. Men en hög siffra är aldrig ett bevis på att koden fungerar. Och ställer någon krav på "90 procent täckning" ska du veta vad man egentligen får.

## Ett beteende per test

Ett bra test svarar på en fråga. Jämför:

```csharp
[Fact]
public void Add_SameDuckTwice_MergesIntoOneLine()
{
    var cart = new Cart();

    cart.Add(Ducks.Classic);
    cart.Add(Ducks.Classic);

    CartItem line = Assert.Single(cart.Items);
    Assert.Equal(2, line.Quantity);
}
```

Den kontrollerar *en sak*: att samma anka slås ihop till en rad. Båda `Assert` hör ihop (en rad, med antal två). Går testet rött vet du direkt vad som är fel.

Tumregel: har testet ordet "och" i namnet, eller flera `Act`, är det troligen två tester.

## Gränsvärden med `[Theory]`

Fel bor vid gränsen. Max fem av samma anka, så vi testar fem och sex:

```csharp
[Theory]
[InlineData(5, true)]    // precis på gränsen
[InlineData(6, false)]   // en för mycket
public void Add_QuantityAroundTheLimit_ThrowsOnlyAbove(int quantity, bool allowed)
{
    var cart = new Cart();

    if (allowed)
    {
        cart.Add(Ducks.Classic, quantity);
        Assert.Equal(quantity, Assert.Single(cart.Items).Quantity);
    }
    else
    {
        Assert.Throws<InvalidOperationException>(() => cart.Add(Ducks.Classic, quantity));
    }
}
```

Observera `if` i ett test: det är en doft av problem (testet har nu en egen logik som kan vara fel). Här är det okej för att få plats i en `Theory`, men finns det bara två fall är två `Fact` ofta tydligare. Välj det som läser bäst.

Samma gäller portot, där gränserna är 500 g och 2 000 g, och kupongen, där gränserna är minsta köp och sista dagen. Lägg märke till vilken dag som är **sista giltiga**:

```csharp
[Theory]
[InlineData(2026, 12, 31, true)]    // sista dagen gäller fortfarande
[InlineData(2027, 1, 1, false)]     // dagen efter: utgången
public void Calculate_AroundExpiry_IsValidThroughTheLastDay(int year, int month, int day, bool valid)
{
    decimal discount = discounts.Calculate(Christmas10, subtotal: 400m, new DateOnly(year, month, day));

    Assert.Equal(valid ? 40m : 0m, discount);
}
```

Står det "giltig till och med 31 december" i kravet är 31 december giltig. Tvekar du: fråga kunden innan du skriver testet.

## Testa beteende, inte implementation

Kundvagnen lagrar raderna i en `List<CartItem>`. Byter vi till en `Dictionary<Product, int>` ska **inga tester behöva ändras**. Det är testet av ett bra test: det vet vad kunden vill, inte hur koden gör.

Ett test som går rött när du bara flyttat runt inuti koden är ett dåligt test. Det kallas ofta ett *skört* test (brittle), och det är vad som får team att sluta tro på sina tester.

## Mutationer: överlever testerna om koden går sönder?

Här är ett bättre mått än täckning, och ni kan göra det för hand. Ändra koden *med flit* och se om något test blir rött. Gör ni det systematiskt kallas det **mutationstestning** (mutation testing): verktyg ändrar koden åt er, till exempel `>=` till `>`, och räknar hur många ändringar som upptäcks.

Vi provade åtta ändringar för hand i `DuckShop`:

| Ändring | Upptäcktes? |
|---|---|
| `subtotal >= 500` blir `subtotal > 500` (frakt) | Ja |
| `<= 500 => 39m` blir `< 500 => 39m` | Ja |
| `today > ExpiresOn` blir `today >= ExpiresOn` | Ja |
| `subtotal < MinimumOrder` blir `subtotal <= MinimumOrder` | Ja |
| `AwayFromZero` blir `ToEven` | Ja |
| `newQuantity > 5` blir `newQuantity >= 5` | Ja |
| `quantity < 1` blir `quantity < 0` | Ja |
| `Product.Price * Quantity` blir `Product.Price` | **Nej, alla tester gröna** |

Den sista är en *överlevande mutant*: koden är fel (kundvagnen glömmer antalet i raden) och ingen märker det. Ingen av våra tester köper mer än en av samma anka och kontrollerar summan. Det är ett hål, och täckningen hade aldrig visat det, för raden körs ju.

Fixen är ett test:

```csharp
[Fact]
public void Subtotal_ThreeOfTheSameDuck_MultipliesByQuantity()
{
    var cart = new Cart();

    cart.Add(Ducks.Classic, 3);

    Assert.Equal(147m, cart.Subtotal);
}
```

Det här är en bra vana inför varje lämning: ändra något i koden och fråga *"vilket test hade upptäckt det?"*. Kan du inte svara saknas ett test.

## Testpyramiden, nu med ankor

```mermaid
flowchart TB
    A["Webbläsartest<br/>klicka i Blazor-sidan, få"]
    B["Integrationstest<br/>kundvagn + databas, några"]
    C["Enhetstester<br/>Cart, ShippingCalculator, DiscountCalculator, många"]
    A --- B --- C
```

I webbshopen:

- **Enhetstest** (många): `Cart`, `ShippingCalculator`, `DiscountCalculator`. Millisekunder, inga beroenden.
- **Integrationstest** (några): beställningen sparas faktiskt i en databas.
- **Webbläsartest** (få): någon klickar sig genom Blazor-sidan till kassan.

Pyramiden är därför det är **billigt att ha rätt i botten**. Har du kapslat in logiken i vanliga klasser, som vi gjort, kan 90 procent av testerna vara snabba. Hade vi lagt räknandet i Blazor-komponenterna skulle varje test kräva en webbläsare.

## Fyra frågor till ett test

1. Kan jag läsa det? Namnet och AAA berättar vad som testas.
2. Går det sönder av rätt skäl? Inte för att ett annat test körts före.
3. Testar det beteende, inte implementation?
4. **Hade det upptäckt att koden är fel?** (mutationsfrågan)

## Proffsens tips

Den vanligaste frågan jag får från nyexaminerade är "hur mycket täckning ska vi ha?". Svaret är att siffran är fel fråga. Jag har sett projekt med 95 procent täckning där ingen vågade ändra något, och projekt med 60 procent där alla sov gott. Skillnaden var inte siffran, utan om testerna *kontrollerade* något. Det är som att räkna hur många gånger vaktmästaren gick förbi dörren, i stället för om den var låst.

## Sammanfattning

- Testtäckning visar vad som **kördes**, inte vad som **kontrollerades**.
- Ett beteende per test. Testa gränserna.
- Testa beteende, inte implementation.
- Fråga: *"vilket test hade upptäckt om jag ändrade den här raden?"*
- Håll logiken utanför UI:t, så blir pyramiden billig.

Koden finns i [exemplet](../examples/duckshop_tdd/). Övningarna står i [12_enhetstester_ovningar.md](../exercises/12_enhetstester_ovningar.md).

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
