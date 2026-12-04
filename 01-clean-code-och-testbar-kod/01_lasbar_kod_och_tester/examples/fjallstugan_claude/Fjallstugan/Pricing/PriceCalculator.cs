namespace Fjallstugan.Pricing;

/// <summary>
/// Räknar ut priset för en bokning. Den räknar bara: ingen utskrift, ingen lagring.
/// Prislista, tillägg och rabatter kommer in utifrån (Dependency Inversion), så att de går att byta och testa var för sig.
/// </summary>
public sealed class PriceCalculator
{
    private readonly IRoomRates roomRates;
    private readonly IReadOnlyList<INightSurcharge> surcharges;
    private readonly IReadOnlyList<IDiscount> discounts;

    public PriceCalculator(
        IRoomRates roomRates,
        IReadOnlyList<INightSurcharge> surcharges,
        IReadOnlyList<IDiscount> discounts)
    {
        this.roomRates = roomRates;
        this.surcharges = surcharges;
        this.discounts = discounts;
    }

    /// <summary>Fjällstugans regler, i rätt ordning.</summary>
    public static PriceCalculator CreateDefault() => new(
        new StandardRoomRates(),
        [new WeekendSurcharge(), new ChristmasSurcharge()],
        [
            // Ordningen är affärslogik: veckorabatten räknas före stammisrabatten (se lektion 3, 15 kr).
            new WeeklyDiscount(),
            new RegularCustomerDiscount(),
            new ChildDiscount()
        ]);

    public PriceBreakdown Calculate(BookingRequest request)
    {
        decimal nightlyRate = roomRates.NightlyRate(request.RoomType);
        decimal basePrice = nightlyRate * request.Nights;

        List<PriceLine> surchargeLines = SumSurcharges(request, nightlyRate);
        decimal total = basePrice + surchargeLines.Sum(line => line.Amount);

        List<PriceLine> discountLines = [];
        foreach (IDiscount discount in discounts)
        {
            decimal amount = discount.DiscountFor(request, total);
            if (amount == 0m)
            {
                continue;
            }

            discountLines.Add(new PriceLine(discount.Name, amount));
            total -= amount;
        }

        // Ett pris kan aldrig bli negativt. Pelles kod kunde ge −150 kr, det gör inte den här.
        return new PriceBreakdown(basePrice, surchargeLines, discountLines, Math.Max(total, 0m));
    }

    private List<PriceLine> SumSurcharges(BookingRequest request, decimal nightlyRate) =>
        surcharges
            .Select(surcharge => new PriceLine(
                surcharge.Name,
                request.EachNight().Sum(night => surcharge.SurchargeFor(night, nightlyRate))))
            .Where(line => line.Amount != 0m)
            .ToList();
}
