namespace AnkFactory;

// All kunskap om hur en kupong ser ut finns här och ingen annanstans.
public sealed class CouponFactory
{
    public Coupon? Create(string code) => code.Trim().ToUpperInvariant() switch
    {
        "JULANKA10" => new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31)),
        "ANKA20" => new Coupon("ANKA20", Percent: 20, MinimumOrder: 500m, ExpiresOn: new DateOnly(2027, 1, 15)),
        "GRATISFRAKT" => new Coupon("GRATISFRAKT", Percent: 0, MinimumOrder: 0m, ExpiresOn: new DateOnly(2027, 1, 31), FreeShipping: true),
        _ => null
    };
}
