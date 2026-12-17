namespace AnkDoubles;

// SPY: gör sitt jobb och skriver upp vad som hände, så att testet kan titta efteråt.
public sealed class SpyConfirmationSender : IConfirmationSender
{
    public List<Order> Sent { get; } = [];

    public void Send(Order order) => Sent.Add(order);
}
