# Demo: Repository med kontraktstester i ankshopen

Ankshopen sparar ordrar. Idag i minnet, imorgon i en JSON-fil, nästa vecka i en databas. Hur vet vi att bytet inte förstör något?

Svaret: vi skriver kontrollerna **en gång, mot interfacet**, och kör dem mot varje lagring. Det kallas ett *kontraktstest*. Lagringen får vara hur ful som helst inuti, men den måste hålla kontraktet.

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `Order.cs`

Ordern är en `record`: ett id och en summa.

```csharp
namespace AnkRepository;

public record Order(Guid Id, decimal Total);
```

## `IOrderRepository.cs`

Kontraktet. Det här är allt resten av programmet får veta om lagringen:

```csharp
namespace AnkRepository;

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
    Order? Find(Guid id);
}
```

Märk att det inte står något om filer, listor eller databaser. Det är hela poängen.

## `InMemoryOrderRepository.cs`

Första lagringen, i en lista i minnet. Snabb och enkel, och bra i tester:

```csharp
namespace AnkRepository;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders.ToList();
    public Order? Find(Guid id) => orders.FirstOrDefault(order => order.Id == id);
}
```

## `JsonFileOrderRepository.cs`

Andra lagringen, i en JSON-fil. Samma kontrakt, helt annan insida:

```csharp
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
```

`All()` läser filen varje gång och `Add` skriver om hela filen. Det är långsamt i en riktig butik, men det räcker för att visa idén.

## `Program.cs`

Här körs fyra kontroller mot båda lagringarna. I kursen skulle de vara xUnit-tester, här är det vanliga `if`-satser så att idén syns:

```csharp
using AnkRepository;

// Kontraktstester: kontrollerna skrivs en gång mot interfacet och körs mot varje lagring.
// (I kursen är det xUnit-tester. Här är det vanliga if-satser så att du ser idén.)

var jsonPath = Path.Combine(Path.GetTempPath(), $"orders-{Guid.NewGuid()}.json");

RunContract("InMemoryOrderRepository", () => new InMemoryOrderRepository());
RunContract("JsonFileOrderRepository", () =>
{
    File.Delete(jsonPath); // färsk fil för varje kontroll
    return new JsonFileOrderRepository(jsonPath);
});

File.Delete(jsonPath);
Console.WriteLine();
Console.WriteLine("Samma fyra kontroller, två lagringar. Inget i kontrollerna ändrades när lagringen byttes.");

static void RunContract(string name, Func<IOrderRepository> create)
{
    Console.WriteLine();
    Console.WriteLine($"--- {name} ---");

    Check("Tomt från början", () => create().All().Count == 0);

    Check("Add, sedan Find ger samma order", () =>
    {
        var repo = create();
        var order = new Order(Guid.NewGuid(), 1200m);
        repo.Add(order);
        var found = repo.Find(order.Id);
        return found is not null && found.Id == order.Id && found.Total == order.Total;
    });

    Check("Okänt id ger null", () => create().Find(Guid.NewGuid()) is null);

    Check("Ordningen bevaras", () =>
    {
        var repo = create();
        var first = new Order(Guid.NewGuid(), 100m);
        var second = new Order(Guid.NewGuid(), 200m);
        repo.Add(first);
        repo.Add(second);
        return repo.All().Select(o => o.Id).SequenceEqual([first.Id, second.Id]);
    });
}

static void Check(string description, Func<bool> test) =>
    Console.WriteLine($"{(test() ? "OK " : "FEL")}  {description}");
```

Titta på `RunContract`. Den tar en `Func<IOrderRepository>`: ett sätt att skapa en lagring. Kontrollerna vet inte vilken de testar.

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

**Bonus att fundera på:** lägg till en tredje lagring, till exempel `CsvOrderRepository`. Du behöver inte röra en enda kontroll. Klarar den de fyra kontrollerna är den en riktig `IOrderRepository`. Fuskar den (till exempel sorterar om ordningen) åker den dit direkt.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
