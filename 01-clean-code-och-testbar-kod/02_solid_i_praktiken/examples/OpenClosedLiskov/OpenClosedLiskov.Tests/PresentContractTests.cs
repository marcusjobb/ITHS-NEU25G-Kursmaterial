public class PresentContractTests
{
    // När någon lägger till en tredje sorts present körs samma test mot den.
    public static TheoryData<IPresent> Presents => new()
    {
        new Toy("Docka", 1m),
        new GiftCard("Presentkort")
    };

    [Theory]
    [MemberData(nameof(Presents))]
    public void WeightKg_NeverThrowsAndIsNotNegative(IPresent present) =>
        Assert.True(present.WeightKg >= 0m);

    [Fact]
    public void TotalWeight_GiftCardAmongToys_CountsAsZero()
    {
        IPresent[] presents = [new Toy("Docka", 1m), new Toy("Tåg", 4m), new GiftCard("Presentkort")];

        Assert.Equal(5m, Sleigh.TotalWeight(presents));
    }
}
