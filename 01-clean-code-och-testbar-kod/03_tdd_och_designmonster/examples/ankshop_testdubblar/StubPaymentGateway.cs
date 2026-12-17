namespace AnkDoubles;

// STUB: ger färdiga svar. Testets indata.
public sealed class StubPaymentGateway(bool succeeds) : IPaymentGateway
{
    public bool Charge(decimal amount) => succeeds;
}
