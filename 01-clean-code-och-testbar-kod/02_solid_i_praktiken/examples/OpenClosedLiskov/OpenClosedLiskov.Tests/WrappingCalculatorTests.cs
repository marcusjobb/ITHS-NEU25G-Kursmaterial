public class WrappingCalculatorTests
{
    private static WrappingCalculator Calculator() =>
        new([new DollRule(), new TrainRule(), new BookRule(), new RocketRule()]);

    [Theory]
    [InlineData(GiftType.Doll, 1, 5)]
    [InlineData(GiftType.Train, 4, 12)]
    [InlineData(GiftType.Book, 1, 3)]
    [InlineData(GiftType.Rocket, 10, 35)]
    public void CostFor_KnownGift_UsesItsRule(GiftType type, int weight, int expected) =>
        Assert.Equal((decimal)expected, Calculator().CostFor(new Gift("X", type, weight)));

    [Fact]
    public void Cost_Rocket_Is25PlusWeight()
    {
        var rule = new RocketRule();

        Assert.Equal(35m, rule.Cost(new Gift("Olle", GiftType.Rocket, 10m)));
    }

    [Fact]
    public void CostFor_GiftTypeWithoutRule_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            Calculator().CostFor(new Gift("X", (GiftType)99, 1m)));

    [Fact]
    public void CostFor_EveryGiftType_HasExactlyOneRule()
    {
        foreach (var type in Enum.GetValues<GiftType>())
        {
            var gift = new Gift("X", type, 1m);

            Assert.Single(AllRules(), rule => rule.AppliesTo(gift));
        }
    }

    // Kontraktstest (LSP som test): varje regel ska hålla samma löfte, även en ny som läggs till.
    public static TheoryData<IWrappingRule> Rules => new()
    {
        new DollRule(),
        new TrainRule(),
        new BookRule(),
        new RocketRule()
    };

    [Theory]
    [MemberData(nameof(Rules))]
    public void Cost_ForEveryGiftItAppliesTo_IsNeverNegative(IWrappingRule rule)
    {
        foreach (var type in Enum.GetValues<GiftType>())
        {
            var gift = new Gift("X", type, 1m);

            if (rule.AppliesTo(gift))
            {
                Assert.True(rule.Cost(gift) >= 0m);
            }
        }
    }

    private static IWrappingRule[] AllRules() =>
        [new DollRule(), new TrainRule(), new BookRule(), new RocketRule()];
}
