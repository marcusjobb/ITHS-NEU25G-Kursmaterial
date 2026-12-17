using Microsoft.Extensions.DependencyInjection;

// DI-demo: Tomtens brevlåda. Tre akter, kör dem i ordning.
// Kör: dotnet run

Akt1_UtanDi();
Akt2_ManuellDi();
Akt3_Container();
Akt4_Livstider();

// ---------------------------------------------------------------
// AKT 1: Utan DI. Klassen skapar sina egna beroenden.
// Problem: vi kan inte testa utan att verkligen "skicka" något.
// ---------------------------------------------------------------
static void Akt1_UtanDi()
{
    Console.WriteLine("\n=== AKT 1: utan DI ===");
    var service = new TightLetterService();
    service.SendWish("Lisa", "en cykel");
    // Hur testar vi att det skickades? Vi kan inte byta ut mailaren.
}

// ---------------------------------------------------------------
// AKT 2: DI för hand. Klassen FÅR sin mailer utifrån (konstruktorn).
// Samma klass fungerar nu med en riktig mailer och en fejk i testet.
// ---------------------------------------------------------------
static void Akt2_ManuellDi()
{
    Console.WriteLine("\n=== AKT 2: DI för hand ===");

    // Vi bestämmer här utanför vilken mailer som används:
    var service = new LetterService(new ConsoleMailer());
    service.SendWish("Lisa", "en cykel");

    // I ett test byter vi ut den mot en fejk. Ingen riktig utskrift:
    var fake = new FakeMailer();
    var testedService = new LetterService(fake);
    testedService.SendWish("Olle", "ett pussel");
    Console.WriteLine($"Testet ser: {fake.Sent.Count} skickat, till '{fake.Sent[0].To}'");
}

// ---------------------------------------------------------------
// AKT 3: Containern gör "new" åt oss. Vi berättar bara vem som
// ska användas när någon ber om ett interface (composition root).
// ---------------------------------------------------------------
static void Akt3_Container()
{
    Console.WriteLine("\n=== AKT 3: container ===");

    var services = new ServiceCollection();
    services.AddTransient<IMailer, ConsoleMailer>();   // "när någon vill ha IMailer: ge ConsoleMailer"
    services.AddTransient<LetterService>();            // containern ser att den behöver en IMailer

    using var provider = services.BuildServiceProvider();

    var service = provider.GetRequiredService<LetterService>();  // containern gör new åt oss
    service.SendWish("Lisa", "en cykel");

    // Vill vi byta mailer? En enda rad ovan. LetterService rörs inte.
}

// ---------------------------------------------------------------
// AKT 4: Livstider och "captive dependency" (fällan).
// Singleton = en enda för hela appen. Scoped = en per "förfrågan".
// ---------------------------------------------------------------
static void Akt4_Livstider()
{
    Console.WriteLine("\n=== AKT 4: livstider och fällan ===");

    var services = new ServiceCollection();
    services.AddScoped<Cart>();                 // en varukorg per kund
    services.AddSingleton<Checkout>();          // en kassa för hela butiken. FEL: beror på en scoped!

    // 4a: utan skydd. Det "funkar", men kassan får en egen korg som aldrig byts ut
    // och som inte tillhör någon kund:
    using (var provider = services.BuildServiceProvider())
    {
        using var kund1 = provider.CreateScope();
        using var kund2 = provider.CreateScope();
        var cart1 = kund1.ServiceProvider.GetRequiredService<Cart>();
        var cart2 = kund2.ServiceProvider.GetRequiredService<Cart>();
        var checkout = provider.GetRequiredService<Checkout>();
        Console.WriteLine($"Kund 1 korg: {cart1.Id}");
        Console.WriteLine($"Kund 2 korg: {cart2.Id}");
        Console.WriteLine($"Kassan använder: {checkout.CartId}   <- varken kund 1 eller kund 2:s korg, och den byts aldrig");
    }

    // 4b: med skydd på. Nu säger .NET ifrån direkt:
    try
    {
        using var skyddad = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }
    catch (Exception e)
    {
        Console.WriteLine("\nMed ValidateOnBuild får vi felet direkt:");
        Console.WriteLine(e.Message.Split('\n')[0]);
    }
}

// --------------------- klasserna -------------------------------

// Akt 1: tight coupling. "new ConsoleMailer()" sitter fast inuti.
class TightLetterService
{
    public void SendWish(string child, string wish)
    {
        var mailer = new ConsoleMailer();
        mailer.Send("tomten@nordpolen.test", $"{child} önskar sig {wish}");
    }
}

// Akt 2 och 3: beroendet kommer utifrån, och det är ett INTERFACE.
interface IMailer
{
    void Send(string to, string text);
}

class LetterService
{
    private readonly IMailer _mailer;

    public LetterService(IMailer mailer)   // här "injiceras" beroendet
    {
        _mailer = mailer;
    }

    public void SendWish(string child, string wish)
    {
        _mailer.Send("tomten@nordpolen.test", $"{child} önskar sig {wish}");
    }
}

class ConsoleMailer : IMailer
{
    public void Send(string to, string text) => Console.WriteLine($"[POST] till {to}: {text}");
}

class FakeMailer : IMailer
{
    public List<(string To, string Text)> Sent { get; } = new();
    public void Send(string to, string text) => Sent.Add((to, text));
}

// Akt 4
class Cart
{
    public Guid Id { get; } = Guid.NewGuid();
}

class Checkout
{
    private readonly Cart _cart;
    public Checkout(Cart cart) { _cart = cart; }
    public Guid CartId => _cart.Id;
}
