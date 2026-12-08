// Varje inslagningsregel är en egen klass som svarar på två frågor:
// gäller jag för den här gåvan, och vad kostar det?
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

// Raketerna: en NY klass. Ingen av de gamla reglerna eller kalkylatorn öppnas.
public sealed class RocketRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Rocket;
    public decimal Cost(Gift gift) => 25m + gift.WeightKg;
}
