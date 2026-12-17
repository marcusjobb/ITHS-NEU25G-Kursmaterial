namespace DiDemo;

// Klassen får sina beroenden utifrån (constructor injection) och känner bara till interfacen.
public class OrderService
{
    private readonly IVisitCounter _counter;
    private readonly IRequestInfo _request;
    private readonly IReceiptPrinter _printer;

    public OrderService(IVisitCounter counter, IRequestInfo request, IReceiptPrinter printer)
    {
        _counter = counter;
        _request = request;
        _printer = printer;
    }

    public string PlaceOrder() =>
        _printer.Print($"Order nr {_counter.Next()} i request {_request.Id}");
}
