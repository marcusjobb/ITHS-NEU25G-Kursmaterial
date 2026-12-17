namespace AnkDoubles;

// FAKE: en riktig, men förenklad, implementation. Du kan fråga den "finns ordern?" (tillstånd).
public sealed class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders.ToList();
}
