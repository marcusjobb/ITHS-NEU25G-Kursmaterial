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
