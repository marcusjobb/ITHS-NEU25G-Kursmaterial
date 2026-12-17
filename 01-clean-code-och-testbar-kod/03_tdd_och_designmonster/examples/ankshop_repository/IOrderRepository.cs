namespace AnkRepository;

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
    Order? Find(Guid id);
}
