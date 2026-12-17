namespace AnkDoubles;

// DUMMY: skickas med för att koden kräver det, men får aldrig användas. Används den ändå smäller det.
public sealed class DummyPaymentGateway : IPaymentGateway
{
    public bool Charge(decimal amount) => throw new InvalidOperationException("En dummy ska aldrig anropas!");
}
