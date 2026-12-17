namespace AnkUnitOfWork;

// Samlar ändringarna och genomför dem tillsammans, eller inte alls.
public sealed class UnitOfWork(OrderRepository orders, StockRepository stock)
{
    private readonly List<Order> pendingOrders = [];
    private readonly List<(Product Product, int Quantity)> pendingSales = [];

    public void RegisterOrder(Order order) => pendingOrders.Add(order);
    public void RegisterSale(Product product, int quantity) => pendingSales.Add((product, quantity));

    public void Commit()
    {
        // Kontrollera allt först. Går något fel ska ingenting ha ändrats.
        foreach (var sale in pendingSales.GroupBy(s => s.Product))
        {
            if (stock.Available(sale.Key) < sale.Sum(s => s.Quantity))
                throw new InvalidOperationException($"Det finns inte nog av {sale.Key.Name}.");
        }

        foreach (var (product, quantity) in pendingSales) stock.Remove(product, quantity);
        foreach (var order in pendingOrders) orders.Add(order);

        Rollback();
    }

    public void Rollback()
    {
        pendingOrders.Clear();
        pendingSales.Clear();
    }
}
