public class SleighRulesTests
{
    [Fact]
    public void EnsureFits_ExactlyAtLimit_IsAllowed()
    {
        var gift = new Gift("Kalle", GiftType.Book, SleighRules.MaxGiftWeightKg);

        new SleighRules().EnsureFits(gift);
    }

    [Fact]
    public void EnsureFits_OverLimit_Throws()
    {
        var gift = new Gift("Kalle", GiftType.Rocket, SleighRules.MaxGiftWeightKg + 0.1m);

        Assert.Throws<InvalidOperationException>(() => new SleighRules().EnsureFits(gift));
    }
}
