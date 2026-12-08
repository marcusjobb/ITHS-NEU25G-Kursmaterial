public class GiftOrderServiceTests
{
    [Fact]
    public void Process_TooHeavyGift_IsNeitherRegisteredNorLabelled()
    {
        var register = new FakeRegister();
        var printer = new FakePrinter();
        var service = new GiftOrderService(new SleighRules(), register, printer);

        Assert.Throws<InvalidOperationException>(() =>
            service.Process(new Gift("Kalle", GiftType.Train, 25m)));

        Assert.Empty(register.Added);
        Assert.Empty(printer.Printed);
    }

    [Fact]
    public void Process_OkGift_IsRegisteredAndLabelled()
    {
        var register = new FakeRegister();
        var printer = new FakePrinter();
        var service = new GiftOrderService(new SleighRules(), register, printer);
        var gift = new Gift("Lisa", GiftType.Doll, 1.2m);

        service.Process(gift);

        Assert.Equal([gift], register.Added);
        Assert.Equal([gift], printer.Printed);
    }
}
