namespace AnkDoubles;

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
}
