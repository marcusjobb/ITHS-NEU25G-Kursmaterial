# Demo: DI-containern och de tre livstiderna

Vem skapar objekten, och hur länge får de leva? I en DI-container svarar du på båda frågorna på ett ställe.

Tre livstider att kunna:

| Livstid | Betyder | Liknelse |
|---|---|---|
| **Singleton** | En enda för hela programmet | Kassaapparaten i butiken |
| **Scoped** | En per scope (i en webbapp: per HTTP-request) | Kundkorgen, en per kund |
| **Transient** | En ny varje gång någon ber om en | Kvittot, en ny remsa varje köp |

Demon har tre interface, tre klasser (en per livstid) och en `OrderService` som använder alla tre.

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `IVisitCounter.cs`

Interface för räknaren, den som ska vara Singleton:

```csharp
namespace DiDemo;

public interface IVisitCounter
{
    int Next();
}
```

## `VisitCounter.cs`

Räknaren. Den minns mellan anropen, för det finns bara en:

```csharp
namespace DiDemo;

// Singleton: en enda instans för hela programmet, så räknaren minns mellan "förfrågningar".
public class VisitCounter : IVisitCounter
{
    private int _count;

    public int Next() => ++_count;
}
```

## `IRequestInfo.cs`

Interface för request-infon, den som ska vara Scoped:

```csharp
namespace DiDemo;

public interface IRequestInfo
{
    string Id { get; }
}
```

## `RequestInfo.cs`

Ett id per scope:

```csharp
namespace DiDemo;

// Scoped: ny instans per scope (i en webbapp: per HTTP-request), delas inom scopet.
public class RequestInfo : IRequestInfo
{
    public string Id { get; } = Guid.NewGuid().ToString()[..8];
}
```

## `IReceiptPrinter.cs`

Interface för kvittoskrivaren, den som ska vara Transient:

```csharp
namespace DiDemo;

public interface IReceiptPrinter
{
    string Print(string text);
}
```

## `ReceiptPrinter.cs`

Ett nytt kvitto-id varje gång:

```csharp
namespace DiDemo;

// Transient: ny instans varje gång någon ber om en.
public class ReceiptPrinter : IReceiptPrinter
{
    private readonly string _id = Guid.NewGuid().ToString()[..8];

    public string Print(string text) => $"[kvitto {_id}] {text}";
}
```

## `OrderService.cs`

Tjänsten som använder alla tre. Den får dem i konstruktorn och känner bara till interfacen:

```csharp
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
```

Det här är *constructor injection*. Klassen vet inte vilken livstid något har, och bryr sig inte.

## `Program.cs`

Här bestäms allt. Steg 1 berättar för containern vad som finns och hur länge det lever, och sedan skapas två "requests":

```csharp
using DiDemo;
using Microsoft.Extensions.DependencyInjection;

// STEG 1: Berätta för containern vad som finns och hur länge det ska leva.
var services = new ServiceCollection();
services.AddSingleton<IVisitCounter, VisitCounter>();   // en enda för hela programmet
services.AddScoped<IRequestInfo, RequestInfo>();        // en per "request" (scope)
services.AddTransient<IReceiptPrinter, ReceiptPrinter>(); // en ny varje gång
services.AddTransient<OrderService>();

// STEG 2: Bygg containern.
var provider = services.BuildServiceProvider();

// STEG 3: Request 1. Ett scope är bara "en request". I en webbapp skapar ASP.NET det åt oss.
var scope1 = provider.CreateScope();
var order1 = scope1.ServiceProvider.GetRequiredService<OrderService>();
var order2 = scope1.ServiceProvider.GetRequiredService<OrderService>();

// STEG 4: Request 2.
var scope2 = provider.CreateScope();
var order3 = scope2.ServiceProvider.GetRequiredService<OrderService>();

// GetRequiredService<OrderService>() ersätter `new OrderService(...)`.
// Containern ser vad konstruktorn behöver och skickar in det.

Console.WriteLine("Request 1:");
Console.WriteLine(order1.PlaceOrder());
Console.WriteLine(order2.PlaceOrder());

Console.WriteLine("Request 2:");
Console.WriteLine(order3.PlaceOrder());

// Titta på utskriften:
//  - Ordernumret räknas upp 1, 2, 3 över båda requesterna  -> Singleton
//  - Request-id är lika inom en request, nytt i nästa      -> Scoped
//  - Kvitto-id är nytt på varje rad                        -> Transient
```

Titta på kommentarerna längst ner och jämför med utskriften:

- ordernumret räknas upp 1, 2, 3 över båda requesterna (Singleton)
- request-id är lika inom en request och nytt i nästa (Scoped)
- kvitto-id är nytt på varje rad (Transient)

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

`GetRequiredService<OrderService>()` ersätter `new OrderService(...)`. Containern ser vad konstruktorn behöver och skickar in det.

**Fällan:** låt aldrig en längre livstid hålla i en kortare. En Singleton som får en Scoped-tjänst injicerad lever kvar med *första* requestens objekt för alltid. Det kallas *captive dependency*, och den visas i nästa demo (Tomtens brevlåda, akt 4).

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
