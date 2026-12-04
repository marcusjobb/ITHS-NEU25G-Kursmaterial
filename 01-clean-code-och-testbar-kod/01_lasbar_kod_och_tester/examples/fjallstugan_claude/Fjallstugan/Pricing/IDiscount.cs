namespace Fjallstugan.Pricing;

/// <summary>
/// En rabatt på hela bokningen. Rabatterna räknas i tur och ordning, och varje rabatt
/// får se summan efter de föregående. Ordningen bestäms på ett ställe: <see cref="PriceCalculator.CreateDefault"/>.
/// </summary>
public interface IDiscount
{
    string Name { get; }

    /// <summary>Rabatten i kronor, räknad på <paramref name="currentTotal"/>. 0 om rabatten inte gäller.</summary>
    decimal DiscountFor(BookingRequest request, decimal currentTotal);
}
