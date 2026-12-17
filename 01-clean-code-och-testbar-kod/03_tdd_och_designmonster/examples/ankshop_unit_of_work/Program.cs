using AnkUnitOfWork;

var pirate = new Product("Piratanka");
var santa = new Product("Tomteanka (sällsynt)");

static StockRepository NewStock(Product pirate, Product santa) =>
    new(new Dictionary<Product, int> { [pirate] = 2, [santa] = 1 }); // bara EN tomteanka finns

Console.WriteLine("--- Utan Unit of Work: ändra en sak i taget ---");
var naiveOrders = new OrderRepository();
var naiveStock = NewStock(pirate, santa);
try
{
    naiveStock.Remove(pirate, 1);   // går bra
    naiveStock.Remove(santa, 2);    // finns bara 1: kastar
    naiveOrders.Add(new Order(Guid.NewGuid(), 1500m));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Köpet föll: {ex.Message}");
}
Console.WriteLine($"Piratankor kvar: {naiveStock.Available(pirate)} (borde vara 2: en försvann för ett köp som aldrig blev av)");
Console.WriteLine($"Ordrar: {naiveOrders.All().Count}");

Console.WriteLine();
Console.WriteLine("--- Med Unit of Work: allt eller inget ---");
var orders = new OrderRepository();
var stock = NewStock(pirate, santa);
var unitOfWork = new UnitOfWork(orders, stock);

unitOfWork.RegisterOrder(new Order(Guid.NewGuid(), 1500m));
unitOfWork.RegisterSale(pirate, 1);
unitOfWork.RegisterSale(santa, 2);

try { unitOfWork.Commit(); }
catch (InvalidOperationException ex) { Console.WriteLine($"Commit föll: {ex.Message}"); }
Console.WriteLine($"Piratankor kvar: {stock.Available(pirate)} (orörd)");
Console.WriteLine($"Ordrar: {orders.All().Count}");

Console.WriteLine();
Console.WriteLine("--- Och när allt finns: commit genomför båda ---");
unitOfWork.Rollback();
unitOfWork.RegisterOrder(new Order(Guid.NewGuid(), 300m));
unitOfWork.RegisterSale(pirate, 1);
unitOfWork.Commit();
Console.WriteLine($"Piratankor kvar: {stock.Available(pirate)}, ordrar: {orders.All().Count}");

Console.WriteLine();
Console.WriteLine("I EF Core gör DbContext det här: inget sparas förrän SaveChanges(), som körs i en transaktion.");
