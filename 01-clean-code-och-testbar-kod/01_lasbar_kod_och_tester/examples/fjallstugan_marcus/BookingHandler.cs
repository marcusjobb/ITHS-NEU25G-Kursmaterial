namespace Fjallstugan;

using System.Globalization;

public class BookingHandler : IBookingAble, IDiscountable
{
    private const int ChildDiscountPerNightAmount = 200;
    private const int MemberDiscountAmount = 150;
    private const int MinimumDaysForWeekDiscount = 7;
    private const decimal NoPrice = 0m;
    private const decimal WeekDiscountFactor = 0.9m;

    private const decimal DeluxeRoomPrice = 2450m;
    private const decimal DoubleRoomPrice = 1295m;
    private const decimal SingleRoomPrice = 895m;

    public static List<string> bookings = [];
    public static List<Booking> newBookings = [];

    private readonly IReadOnlyList<IPriceRule> _priceRules;

    public BookingHandler()
        : this([new WeekendPriceRule(), new ChristmasPriceRule()])
    {
    }

    public BookingHandler(IReadOnlyList<IPriceRule> priceRules)
    {
        _priceRules = priceRules;
    }

    public decimal Book(BookingRequest request)
    {
        BookingReceipt receipt = CreateReceipt(request);

        SaveBooking(request, receipt.TotalPrice);
        PrintBooking(request.Name, receipt.TotalPrice);

        return receipt.TotalPrice;
    }

    public BookingReceipt CreateReceipt(BookingRequest request)
    {
        decimal basePrice = CalculateBasePrice(request.StartDay, request.DaysStaying, GetPrice(request.RoomType));
        decimal christmasSurcharge = CalculateChristmasSurcharge(request.StartDay, request.DaysStaying, GetPrice(request.RoomType));

        decimal totalBeforeDiscounts = basePrice + christmasSurcharge;
        decimal weekDiscount = GetWeekDiscountAmount(request.DaysStaying, totalBeforeDiscounts);
        decimal discountedTotal = totalBeforeDiscounts - weekDiscount;
        decimal memberDiscount = request.Discount ? MemberDiscountAmount : NoPrice;
        decimal childDiscount = GetChildDiscountAmount(request.HasChildren, request.DaysStaying);

        decimal totalPrice = discountedTotal - memberDiscount - childDiscount;
        if (totalPrice < NoPrice)
        {
            totalPrice = NoPrice;
        }

        return new BookingReceipt
        {
            BasePrice = basePrice,
            ChildDiscount = childDiscount,
            ChristmasSurcharge = christmasSurcharge,
            CustomerName = request.Name,
            DaysStaying = request.DaysStaying,
            MemberDiscount = memberDiscount,
            RoomName = request.RoomType.ToString(),
            StartDate = DateOnly.FromDateTime(request.StartDay),
            TotalPrice = totalPrice,
            WeekDiscount = weekDiscount,
        };
    }

    public decimal GetChildDiscount(bool hasChildren, int daysStaying, decimal totalPrice)
    {
        return totalPrice - GetChildDiscountAmount(hasChildren, daysStaying);
    }

    public decimal GetMemberDiscount(bool discount, decimal totalPrice)
    {
        if (discount)
        {
            return totalPrice - MemberDiscountAmount;
        }

        return totalPrice;
    }

    public decimal GetSpoiledBratDiscount(bool hasChildren, decimal totalprice)
    {
        return totalprice;
    }

    public decimal GetWeekDiscount(int daysStaying, decimal totalPrice)
    {
        if (daysStaying >= MinimumDaysForWeekDiscount)
        {
            return totalPrice * WeekDiscountFactor;
        }

        return totalPrice;
    }

    protected virtual decimal CalculateBaseNightPrice(decimal baseNightPrice, DateTime date)
    {
        if (WeekendPriceRule.IsWeekend(date))
        {
            return baseNightPrice * WeekendPriceRule.WeekendMultiplier;
        }

        return baseNightPrice;
    }

    protected virtual decimal CalculateBasePrice(DateTime startDay, int daysStaying, decimal baseNightPrice)
    {
        decimal totalPrice = NoPrice;

        for (int i = 0; i < daysStaying; i++)
        {
            DateTime day = startDay.AddDays(i);
            totalPrice += CalculateBaseNightPrice(baseNightPrice, day);
        }

        return totalPrice;
    }

    protected virtual decimal CalculateChristmasSurcharge(DateTime startDay, int daysStaying, decimal baseNightPrice)
    {
        decimal surcharge = NoPrice;

        for (int i = 0; i < daysStaying; i++)
        {
            DateTime day = startDay.AddDays(i);
            if (ChristmasPriceRule.IsChristmas(day))
            {
                surcharge += baseNightPrice * (ChristmasPriceRule.ChristmasMultiplier - 1m);
            }
        }

        return surcharge;
    }

    protected virtual decimal CalculateCostPerDays(DateTime startDay, int daysStaying, decimal baseNightPrice)
    {
        decimal totalPrice = NoPrice;

        for (int i = 0; i < daysStaying; i++)
        {
            DateTime day = startDay.AddDays(i);
            totalPrice += CalculateNightPrice(baseNightPrice, day);
        }

        return totalPrice;
    }

    protected virtual decimal CalculateCostPerDays(DateTime startDay, int daysStaying, decimal price, decimal totalPrice)
    {
        return CalculateCostPerDays(startDay, daysStaying, price);
    }

    protected virtual decimal CalculateNightPrice(decimal baseNightPrice, DateTime date)
    {
        decimal nightPrice = baseNightPrice;

        foreach (IPriceRule priceRule in _priceRules)
        {
            decimal rulePrice = priceRule.CalculateNightPrice(baseNightPrice, date);
            nightPrice += rulePrice - baseNightPrice;
        }

        return nightPrice;
    }

    protected virtual decimal GetPrice(RoomType roomType)
    {
        return roomType switch
        {
            RoomType.Single => SingleRoomPrice,
            RoomType.Double => DoubleRoomPrice,
            RoomType.Deluxe => DeluxeRoomPrice,
            _ => SingleRoomPrice,
        };
    }

    private decimal GetChildDiscountAmount(bool hasChildren, int daysStaying)
    {
        if (hasChildren)
        {
            return ChildDiscountPerNightAmount * daysStaying;
        }

        return NoPrice;
    }

    private static bool IsWeekend(DateTime date)
    {
        return WeekendPriceRule.IsWeekend(date);
    }

    private decimal GetWeekDiscountAmount(int daysStaying, decimal totalPrice)
    {
        if (daysStaying >= MinimumDaysForWeekDiscount)
        {
            return totalPrice - (totalPrice * WeekDiscountFactor);
        }

        return NoPrice;
    }

    private void PrintBooking(string name, decimal totalPrice)
    {
        Console.WriteLine("Bokat: " + name + " " + totalPrice.ToString(CultureInfo.InvariantCulture) + " kr");
    }

    private void SaveBooking(BookingRequest request, decimal totalPrice)
    {
        bookings.Add(request.Name + ";" + request.StartDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" + request.DaysStaying + ";" + totalPrice.ToString(CultureInfo.InvariantCulture));

        newBookings.Add(new BookingBuilder()
            .WithName(request.Name)
            .WithDate(request.StartDay)
            .WithDaysStaying(request.DaysStaying)
            .WithTotalPrice(totalPrice)
            .Build());
    }
}
