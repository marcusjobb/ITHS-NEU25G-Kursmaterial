public static class Sleigh
{
    public static decimal TotalWeight(IEnumerable<IPresent> presents) => presents.Sum(p => p.WeightKg);
}
