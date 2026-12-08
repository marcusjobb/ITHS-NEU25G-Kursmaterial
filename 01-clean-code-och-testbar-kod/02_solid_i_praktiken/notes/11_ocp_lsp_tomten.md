# OCP och LSP med tomtens verkstad

Tomten har fått många nya önskemål, och varje nytt leksakstyp ger ett nytt sätt att slå in. Nu ska ordersystemet tåla att växa utan att någon bryter något som redan fungerar.

## OCP: öppen för utökning, stängd för ändring

Principen (Bertrand Meyer, 1988, omformulerad av Martin) säger att man ska kunna *lägga till* beteende utan att *öppna kod som redan fungerar och är testad*.

### Tomtens första försök

Inslagningen kostar olika mycket beroende på vad gåvan är:

```csharp
public decimal WrappingCost(Gift gift) => gift.Type switch
{
    GiftType.Doll => 5m,
    GiftType.Train => 12m,
    GiftType.Book => 3m,
    _ => throw new InvalidOperationException($"Ingen inslagningsregel för {gift.Type}.")
};
```

Det fungerar fint, tills tomten säger: *"Vi ska börja göra raketer. De kräver särskild inslagning."* Då måste någon öppna `WrappingCost`, som redan är testad, och ändra den. Varje ny leksak är en ny chans att råka förstöra de gamla.

### Reglerna som egna klasser

Varje inslagningsregel blir en klass som kan svara på två frågor: gäller jag för den här gåvan, och vad kostar det?

```csharp
public interface IWrappingRule
{
    bool AppliesTo(Gift gift);
    decimal Cost(Gift gift);
}

public sealed class DollRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Doll;
    public decimal Cost(Gift gift) => 5m;
}

public sealed class TrainRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Train;
    public decimal Cost(Gift gift) => 12m;
}

public sealed class BookRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Book;
    public decimal Cost(Gift gift) => 3m;
}

public sealed class WrappingCalculator(IEnumerable<IWrappingRule> rules)
{
    public decimal CostFor(Gift gift) =>
        rules.FirstOrDefault(rule => rule.AppliesTo(gift))?.Cost(gift)
        ?? throw new InvalidOperationException($"Ingen inslagningsregel för {gift.Type}.");
}
```

Och nu raketerna:

```csharp
public sealed class RocketRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Rocket;
    public decimal Cost(Gift gift) => 25m + gift.WeightKg;
}
```

Ny klass, en rad där reglerna sätts ihop. `WrappingCalculator` och de gamla reglerna är orörda. Det är OCP.

Vi har fortfarande en ändring: `GiftType.Rocket` måste finnas i enumen. Det är ett pris vi betalar, och det är rimligt. OCP betyder inte att *ingenting* ändras, utan att det som redan räknar rätt inte öppnas.

### Testet visar att det håller

```csharp
[Theory]
[InlineData(GiftType.Doll, 1, 5)]
[InlineData(GiftType.Train, 4, 12)]
[InlineData(GiftType.Book, 1, 3)]
[InlineData(GiftType.Rocket, 10, 35)]
public void CostFor_KnownGift_UsesItsRule(GiftType type, double weight, double expected) =>
    Assert.Equal((decimal)expected, Calculator().CostFor(new Gift("X", type, (decimal)weight)));
```

### OCP kan också överdrivas

Varje abstraktion är en gissning om vad som kommer att ändras. Gissar du fel har du lagt till kod utan nytta. Tumregel: abstrahera vid **tredje varianten**, inte första. Tomten hade tre leksakstyper och en fjärde på väg, så här var det motiverat.

## LSP: kontraktet är mer än signaturen

Liskov Substitution Principle (Barbara Liskov, 1987): **där koden förväntar sig en bastyp ska vilken subtyp som helst fungera**, utan överraskningar. Det räcker inte att koden kompilerar. Subtypen måste hålla löftena som basen ger.

### Presentkortet som inte väger något

Släden vill veta vad allt väger:

```csharp
public interface IPresent
{
    string Name { get; }
    decimal WeightKg { get; }
}

public sealed class Toy(string name, decimal weightKg) : IPresent
{
    public string Name => name;
    public decimal WeightKg => weightKg;
}

public static class Sleigh
{
    public static decimal TotalWeight(IEnumerable<IPresent> presents) => presents.Sum(p => p.WeightKg);
}
```

Så kommer en nisse med en idé: *"Vi ger bort presentkort också!"* Ett presentkort har ingen vikt, och nissen skriver:

```csharp
public sealed class GiftCard(string name) : IPresent
{
    public string Name => name;
    public decimal WeightKg => throw new NotSupportedException("Ett presentkort väger inget.");
}
```

Det kompilerar. Men `Sleigh.TotalWeight` kraschar så fort ett presentkort ligger i listan, och släden kan inte lastas. Subtypen bröt löftet "jag har alltid en vikt".

### Två sätt att laga det

**A. Håll kontraktet.** Ett kort väger noll:

```csharp
public sealed class GiftCard(string name) : IPresent
{
    public string Name => name;
    public decimal WeightKg => 0m;
}
```

**B. Ändra kontraktet.** Dela upp i `IPresent` (har ett namn) och `IWeighable` (har en vikt). `TotalWeight` tar bara de som väger något.

A är enklare och räcker när noll är ett ärligt svar. B är ärligare när det *inte* finns något rimligt värde.

### Kontraktstestet

```csharp
public static TheoryData<IPresent> Presents => new()
{
    new Toy("Docka", 1m),
    new GiftCard("Presentkort")
};

[Theory]
[MemberData(nameof(Presents))]
public void WeightKg_NeverThrowsAndIsNotNegative(IPresent present) =>
    Assert.True(present.WeightKg >= 0m);
```

När någon lägger till en tredje sorts present körs samma test mot den. Det är LSP som ett test.

## Övning: hitta kontraktet

🟢 Lägg till `RocketRule` och skriv testet först. Vad kostar en raket på 10 kg att slå in? (Se tabellen i `[InlineData]` ovan.)

🟡 Skriv ett nytt kontraktstest: `Cost` ska aldrig vara negativ, för varje regel i `WrappingCalculator`. Vilka krav på `Gift` måste du ställa för att testet ska vara rättvist?

🔴 Hitta ett LSP-brott i .NET:s egna klasser. Tips: vad händer om du anropar `Add` på en `ReadOnlyCollection<T>` via interfacet `ICollection<T>`?

<details>
<summary>Lösningsförslag</summary>

🟢 En raket på 10 kg kostar 25 + 10 = **35 kr**. Testet:

```csharp
[Fact]
public void Cost_Rocket_Is25PlusWeight()
{
    var rule = new RocketRule();

    Assert.Equal(35m, rule.Cost(new Gift("Olle", GiftType.Rocket, 10m)));
}
```

🟡 Kravet är att vikten inte är negativ, annars blir `25 + vikt` fel av en annan orsak. Det visar att ett kontrakt ofta beror på vilka värden man *tillåter in*: man kan skärpa `Gift` så att den vägrar negativ vikt, och då slipper reglerna försvara sig själva.

🔴 `ReadOnlyCollection<T>` implementerar `ICollection<T>`, som har `Add`. Anropet kastar `NotSupportedException`. Kod som tar emot en `ICollection<T>` och lägger till något fungerar med en `List<T>` men kraschar med en `ReadOnlyCollection<T>`. Det är ett klassiskt LSP-brott, och det är därför `IReadOnlyCollection<T>` finns.

</details>

## Frågor att fundera på

1. Hur många av era egna interface har ett kontrakt som bara finns i någons huvud?
2. När är A ("noll") ett bättre svar än B (dela interfacet)?
3. Var skulle ni *inte* abstrahera, trots att OCP lockar?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
