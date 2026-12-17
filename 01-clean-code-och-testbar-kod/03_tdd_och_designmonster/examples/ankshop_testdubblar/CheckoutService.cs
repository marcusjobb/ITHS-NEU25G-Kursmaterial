namespace AnkDoubles;

// Fyra beroenden som pratar med omvärlden. I ett test vill vi byta ut dem alla.
public sealed class CheckoutService(
    IOrderRepository orders,
    IPaymentGateway payments,
    IClock clock,
    IConfirmationSender confirmations)
{
    public Order Checkout(decimal total)
    {
        if (total <= 0) throw new InvalidOperationException("Kundvagnen är tom.");
        if (!payments.Charge(total)) throw new PaymentDeclinedException();

        var order = new Order(Guid.NewGuid(), total, clock.Today);
        orders.Add(order);
        confirmations.Send(order);
        return order;
    }
}
