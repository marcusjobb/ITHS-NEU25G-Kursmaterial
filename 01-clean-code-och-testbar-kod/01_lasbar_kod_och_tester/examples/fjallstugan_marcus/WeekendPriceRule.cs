namespace Fjallstugan;

public class WeekendPriceRule : IPriceRule
{
    public const decimal WeekendMultiplier = 1.25m;

    public decimal CalculateNightPrice(decimal baseNightPrice, DateTime date)
    {
        return IsWeekend(date) ? baseNightPrice * WeekendMultiplier : baseNightPrice;
    }

    public static bool IsWeekend(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday;
    }
}
