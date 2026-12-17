namespace AnkDoubles;

// MOCK: vi FÖRVÄNTAR oss ett visst anrop och kontrollerar att det skedde. Testets utdata.
// (NSubstitute gör det här åt dig med payments.Received(1).Charge(1200m).)
public sealed class MockPaymentGateway : IPaymentGateway
{
    private readonly List<decimal> charges = [];

    public bool Charge(decimal amount)
    {
        charges.Add(amount);
        return true;
    }

    public bool ChargedExactlyOnce(decimal amount) => charges.Count == 1 && charges[0] == amount;
    public bool NeverCharged() => charges.Count == 0;
}
