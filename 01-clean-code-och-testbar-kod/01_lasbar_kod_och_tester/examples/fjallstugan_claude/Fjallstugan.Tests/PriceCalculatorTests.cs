using Fjallstugan.Pricing;

namespace Fjallstugan.Tests;

public class PriceCalculatorTests
{
    private readonly PriceCalculator calculator = PriceCalculator.CreateDefault();

    [Theory]
    [InlineData("2026-12-07", 2, RoomType.Standard, false, 1790.00)]   // mån–tis
    [InlineData("2026-12-11", 2, RoomType.Standard, false, 2237.50)]   // fre–lör, helgtillägg båda nätterna
    [InlineData("2026-12-06", 2, RoomType.Standard, false, 1790.00)]   // sön–mån: söndag är inte helg
    [InlineData("2026-12-07", 6, RoomType.Standard, false, 5817.50)]   // 6 nätter: ingen veckorabatt
    [InlineData("2026-12-07", 7, RoomType.Family, false, 8741.25)]     // en vecka, veckorabatt
    [InlineData("2026-12-07", 7, RoomType.Family, true, 8591.25)]      // vecka + stammis, i Pelles ordning
    public void Calculate_GivesSamePriceAsPelle(string checkIn, int nights, RoomType roomType, bool isRegular, double expected)
    {
        var request = new BookingRequest("Test", DateOnly.Parse(checkIn), nights, roomType, isRegular);

        PriceBreakdown price = calculator.Calculate(request);

        Assert.Equal((decimal)expected, price.Total);
    }

    [Fact]
    public void Calculate_WithChildren_Gives200KronorOffPerNight()
    {
        var request = new BookingRequest("Familjen", new DateOnly(2026, 12, 7), 2, RoomType.Standard, hasChildren: true);

        PriceBreakdown price = calculator.Calculate(request);

        Assert.Equal(1390m, price.Total); // 1 790 − 2 × 200
        Assert.Contains(new PriceLine("Barnrabatt", 400m), price.Discounts);
    }

    [Fact]
    public void Calculate_WeekWithRegularAndChildren_AppliesDiscountsInOrder()
    {
        var request = new BookingRequest("Familjen", new DateOnly(2026, 12, 7), 7, RoomType.Family, isRegularCustomer: true, hasChildren: true);

        PriceBreakdown price = calculator.Calculate(request);

        Assert.Equal(
            [new PriceLine("Veckorabatt", 971.25m), new PriceLine("Stammisrabatt", 150m), new PriceLine("Barnrabatt", 1400m)],
            price.Discounts);
        Assert.Equal(7191.25m, price.Total); // 9 712,50 × 0,9 − 150 − 1 400
    }

    [Theory]
    [InlineData("2026-12-24", 1342.50)]   // julafton, torsdag: +50 %
    [InlineData("2026-12-25", 1566.25)]   // juldagen, fredag: +25 % helg och +50 % jul
    [InlineData("2026-12-27", 895.00)]    // söndag efter jul: inget tillägg
    public void Calculate_ChristmasNight_AddsSurcharge(string night, double expected)
    {
        var request = new BookingRequest("Test", DateOnly.Parse(night), 1, RoomType.Standard);

        PriceBreakdown price = calculator.Calculate(request);

        Assert.Equal((decimal)expected, price.Total);
    }

    [Fact]
    public void Calculate_NeverGivesNegativePrice()
    {
        var generous = new PriceCalculator(new StandardRoomRates(), [], [new FixedDiscount(10_000m)]);
        var request = new BookingRequest("Test", new DateOnly(2026, 12, 7), 1, RoomType.Standard);

        PriceBreakdown price = generous.Calculate(request);

        Assert.Equal(0m, price.Total);
    }

    private sealed class FixedDiscount(decimal amount) : IDiscount
    {
        public string Name => "Testrabatt";

        public decimal DiscountFor(BookingRequest request, decimal currentTotal) => amount;
    }
}
