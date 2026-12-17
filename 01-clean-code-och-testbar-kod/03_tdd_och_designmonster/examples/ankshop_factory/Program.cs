using AnkFactory;

Console.WriteLine("--- Problemet: new på flera ställen (Shotgun Surgery) ---");
var checkoutCoupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31));
var adminCoupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 250m, ExpiresOn: new DateOnly(2026, 12, 31)); // någon ändrade bara här
Console.WriteLine($"Kassan säger minsta order {checkoutCoupon.MinimumOrder} kr, adminsidan säger {adminCoupon.MinimumOrder} kr. Samma kupong, två regler.");

Console.WriteLine();
Console.WriteLine("--- Lösningen: en factory ---");
var factory = new CouponFactory();

foreach (var typed in new[] { "JULANKA10", "julanka10", "  JulAnka10 ", "ANKA20", "GRATISFRAKT", "FUSKKOD" })
{
    var coupon = factory.Create(typed);
    Console.WriteLine(coupon is null
        ? $"'{typed}' -> okänd kod (null, inget undantag: kunder skriver fel varje dag)"
        : $"'{typed}' -> {coupon.Code}: {coupon.Percent} %, minst {coupon.MinimumOrder} kr, gratis frakt: {coupon.FreeShipping}");
}
