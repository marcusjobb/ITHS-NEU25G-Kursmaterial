using System.Text.Json;

namespace AnkRepository;

public sealed class JsonFileOrderRepository(string path) : IOrderRepository
{
    public void Add(Order order)
    {
        var orders = All().ToList();
        orders.Add(order);
        File.WriteAllText(path, JsonSerializer.Serialize(orders));
    }

    public IReadOnlyList<Order> All() =>
        File.Exists(path) ? JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(path)) ?? [] : [];

    public Order? Find(Guid id) => All().FirstOrDefault(order => order.Id == id);
}
