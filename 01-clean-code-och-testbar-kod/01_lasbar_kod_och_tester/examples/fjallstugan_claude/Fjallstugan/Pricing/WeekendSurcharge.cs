namespace Fjallstugan.Pricing;

/// <summary>Fredags- och lördagsnätter kostar 25 % mer. Söndag räknas inte som helg, precis som hos Pelle.</summary>
public sealed class WeekendSurcharge : INightSurcharge
{
    private const decimal SurchargeRate = 0.25m;

    public string Name => "Helgtillägg";

    public decimal SurchargeFor(DateOnly night, decimal nightlyRate) =>
        IsWeekendNight(night) ? nightlyRate * SurchargeRate : 0m;

    private static bool IsWeekendNight(DateOnly night) =>
        night.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
}
