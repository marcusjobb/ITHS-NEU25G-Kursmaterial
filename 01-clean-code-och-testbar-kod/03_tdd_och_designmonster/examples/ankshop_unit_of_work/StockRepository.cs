namespace AnkUnitOfWork;

public sealed class StockRepository(Dictionary<Product, int> stock)
{
    public int Available(Product product) => stock.GetValueOrDefault(product);

    public void Remove(Product product, int quantity)
    {
        if (Available(product) < quantity)
            throw new InvalidOperationException($"Det finns inte nog av {product.Name}.");

        stock[product] -= quantity;
    }
}
