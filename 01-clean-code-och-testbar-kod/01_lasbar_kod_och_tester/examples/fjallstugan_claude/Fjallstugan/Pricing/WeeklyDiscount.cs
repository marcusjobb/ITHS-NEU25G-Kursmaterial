namespace Fjallstugan.Pricing;

/// <summary>Sju nätter eller fler ger 10 % rabatt.</summary>
public sealed class WeeklyDiscount : IDiscount
{
    private const int NightsRequired = 7;
    private const decimal DiscountRate = 0.10m;

    public string Name => "Veckorabatt";

    public decimal DiscountFor(BookingRequest request, decimal currentTotal) =>
        request.Nights >= NightsRequired ? currentTotal * DiscountRate : 0m;
}
