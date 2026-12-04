namespace Fjallstugan.Pricing;

/// <summary>Barnrabatten, uppgiften i lektion 2: 200 kr per natt när familjen har barn med sig.</summary>
public sealed class ChildDiscount : IDiscount
{
    private const decimal AmountPerNight = 200m;

    public string Name => "Barnrabatt";

    public decimal DiscountFor(BookingRequest request, decimal currentTotal) =>
        request.HasChildren ? AmountPerNight * request.Nights : 0m;
}
