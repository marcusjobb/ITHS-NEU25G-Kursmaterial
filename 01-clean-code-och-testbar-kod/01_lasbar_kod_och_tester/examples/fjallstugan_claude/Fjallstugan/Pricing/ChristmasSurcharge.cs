namespace Fjallstugan.Pricing;

/// <summary>Nätterna 24–26 december kostar 50 % mer. Gäller utöver ett eventuellt helgtillägg.</summary>
public sealed class ChristmasSurcharge : INightSurcharge
{
    private const decimal SurchargeRate = 0.50m;
    private const int December = 12;
    private const int FirstDay = 24;
    private const int LastDay = 26;

    public string Name => "Jultillägg";

    public decimal SurchargeFor(DateOnly night, decimal nightlyRate) =>
        IsChristmasNight(night) ? nightlyRate * SurchargeRate : 0m;

    private static bool IsChristmasNight(DateOnly night) =>
        night.Month == December && night.Day is >= FirstDay and <= LastDay;
}
