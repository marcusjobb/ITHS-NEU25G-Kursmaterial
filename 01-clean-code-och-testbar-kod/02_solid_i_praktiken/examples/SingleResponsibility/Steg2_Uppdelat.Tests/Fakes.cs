// Små fakes: de samlar bara det de får i en lista. Ingen konsol, ingen databas.
public sealed class FakeRegister : IOrderRegister
{
    public List<Gift> Added { get; } = [];

    public void Add(Gift gift) => Added.Add(gift);
}

public sealed class FakePrinter : ILabelPrinter
{
    public List<Gift> Printed { get; } = [];

    public void Print(Gift gift) => Printed.Add(gift);
}
