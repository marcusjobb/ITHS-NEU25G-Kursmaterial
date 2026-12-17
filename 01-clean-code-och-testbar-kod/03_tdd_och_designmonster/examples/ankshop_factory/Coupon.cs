namespace AnkFactory;

public record Coupon(string Code, int Percent, decimal MinimumOrder, DateOnly ExpiresOn, bool FreeShipping = false);
