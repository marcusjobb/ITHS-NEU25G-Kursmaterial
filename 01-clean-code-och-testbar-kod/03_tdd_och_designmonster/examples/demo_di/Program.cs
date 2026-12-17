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
