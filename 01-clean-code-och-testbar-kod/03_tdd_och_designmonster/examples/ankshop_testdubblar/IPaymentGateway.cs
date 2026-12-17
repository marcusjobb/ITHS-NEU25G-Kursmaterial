namespace AnkDoubles;

public interface IPaymentGateway
{
    bool Charge(decimal amount);
}
