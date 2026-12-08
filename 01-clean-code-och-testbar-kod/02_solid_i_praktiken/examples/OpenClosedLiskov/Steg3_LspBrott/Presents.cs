// Löftet i kontraktet: alla presenter har en vikt.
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

// Det här KOMPILERAR, men bryter löftet "jag har alltid en vikt".
public sealed class GiftCard(string name) : IPresent
{
    public string Name => name;
    public decimal WeightKg => throw new NotSupportedException("Ett presentkort väger inget.");
}
