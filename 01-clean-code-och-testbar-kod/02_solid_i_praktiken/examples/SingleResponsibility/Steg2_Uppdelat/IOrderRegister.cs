// Aktör: Tomtemor. Ändras när bokföringen ändras (till exempel en databas).
public interface IOrderRegister
{
    void Add(Gift gift);
}

public sealed class InMemoryOrderRegister : IOrderRegister
{
    private readonly List<Gift> _orders = [];

    public IReadOnlyList<Gift> Orders => _orders;

    public void Add(Gift gift) => _orders.Add(gift);
}
