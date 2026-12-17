# Demo: Unit of Work, allt eller inget

En kund köper en piratanka och en sällsynt tomteanka. Det finns bara en tomteanka. Vad ska hända?

Utan Unit of Work: piratankan försvinner ur lagret, tomteankan kraschar, ordern sparas aldrig. Kunden får ingenting, men lagret har tappat en anka. Det är en **halv ändring**, och de är värst.

Med Unit of Work samlar vi ändringarna, kontrollerar allt först och genomför antingen alla eller ingen.

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `Product.cs`

En produkt är bara ett namn:

```csharp
namespace AnkUnitOfWork;

public record Product(string Name);
```

## `Order.cs`

En order har id och summa:

```csharp
namespace AnkUnitOfWork;

public record Order(Guid Id, decimal Total);
```

## `OrderRepository.cs`

Ordrarna sparas i en lista:

```csharp
namespace AnkUnitOfWork;

public sealed class OrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders.ToList();
}
```

## `StockRepository.cs`

Lagret håller koll på hur många som finns och kastar om det inte räcker:

```csharp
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
```

`Remove` ändrar direkt. Anropar du den två gånger och den andra kastar, är den första ändringen redan gjord.

## `UnitOfWork.cs`

Här är mönstret: ändringarna *registreras* först, och sker bara vid `Commit`:

```csharp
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
```

Läs `Commit` uppifrån. Först kontrolleras **allt**, och först när allt är ok ändras något. `Rollback` kastar bara bort det som väntade.

## `Program.cs`

Demon kör samma köp utan och med Unit of Work, och sedan ett köp som går igenom:

```csharp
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
```

Jämför "Piratankor kvar" i de två första delarna. Utan Unit of Work är det en mindre än det borde vara.

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

**Koppling till EF Core:** `DbContext` är en Unit of Work. Inget sparas förrän du anropar `SaveChanges()`, som körs i en databastransaktion. Du bygger alltså inte det här själv i en riktig app, men nu vet du vad som händer under huven.

**Ärlig begränsning:** vår `Commit` kontrollerar först och ändrar sedan, men den är inte en riktig transaktion. Kraschar programmet *mitt* i ändringarna finns ingen återställning. Databaser löser det på riktigt.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
