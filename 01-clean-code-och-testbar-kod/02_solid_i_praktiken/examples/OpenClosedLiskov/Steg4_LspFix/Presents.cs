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

// Lösning A: håll kontraktet. Ett presentkort väger noll, och noll är ett ärligt svar.
//
// Lösning B (när det INTE finns något rimligt värde): ändra kontraktet. Dela i IPresent (har ett
// namn) och IWeighable (har en vikt), och låt Sleigh.TotalWeight bara ta de som väger något.
public sealed class GiftCard(string name) : IPresent
{
    public string Name => name;
    public decimal WeightKg => 0m;
}
