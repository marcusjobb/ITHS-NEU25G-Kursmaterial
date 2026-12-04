namespace Fjallstugan.Pricing;

/// <summary>Stammisar får 150 kr rabatt per bokning (Pelles <c>bool f</c>).</summary>
public sealed class RegularCustomerDiscount : IDiscount
{
    private const decimal Amount = 150m;

    public string Name => "Stammisrabatt";

    public decimal DiscountFor(BookingRequest request, decimal currentTotal) =>
        request.IsRegularCustomer ? Amount : 0m;
}
