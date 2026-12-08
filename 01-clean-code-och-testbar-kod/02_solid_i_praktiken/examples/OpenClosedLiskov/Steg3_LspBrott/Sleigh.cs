public static class Sleigh
{
    // Koden litar på kontraktet: varje IPresent har en vikt.
    public static decimal TotalWeight(IEnumerable<IPresent> presents) => presents.Sum(p => p.WeightKg);
}
