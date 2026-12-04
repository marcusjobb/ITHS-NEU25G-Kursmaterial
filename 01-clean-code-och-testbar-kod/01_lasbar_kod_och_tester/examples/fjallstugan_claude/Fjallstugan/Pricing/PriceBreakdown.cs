namespace Fjallstugan.Pricing;

/// <summary>Hela uträkningen: grundpris, tillägg, rabatter och vad kunden betalar.</summary>
public sealed record PriceBreakdown(
    decimal BasePrice,
    IReadOnlyList<PriceLine> Surcharges,
    IReadOnlyList<PriceLine> Discounts,
    decimal Total);
