namespace Fjallstugan;

public class ChristmasPriceRule : IPriceRule
{
    public const int ChristmasEndDay = 26;
    public const int ChristmasMonth = 12;
    public const int ChristmasStartDay = 24;
    public const decimal ChristmasMultiplier = 1.50m;

    public decimal CalculateNightPrice(decimal baseNightPrice, DateTime date)
    {
        return IsChristmas(date) ? baseNightPrice * ChristmasMultiplier : baseNightPrice;
    }

    public static bool IsChristmas(DateTime date)
    {
        return date.Month == ChristmasMonth
            && date.Day >= ChristmasStartDay
            && date.Day <= ChristmasEndDay;
    }
}
