# Övningar: Dependency Injection (lektion 7)

Repetera gärna först: https://marcusjobb.github.io/YRGO-CLO26-Portal/solid-guide.html (bero på löften).

Utgå från `BookingService`, `IBookingStore` och `INotifier` från förra lektionens övning 2. Det går bra att göra det i ett nytt konsolprojekt.

Paketet som behövs: `dotnet add package Microsoft.Extensions.DependencyInjection`

---

## 🟢 Övning 1: Sätt ihop för hand (composition root)

Skapa `ConsoleNotifier : INotifier` och `FileBookingStore : IBookingStore`. Skriv `Program.cs` som skapar dem, ger dem till `BookingService` och bokar en gäst.

**Fråga:** var i programmet gör du alla `new`? Varför just där?

<details>
<summary>Lösningsförslag</summary>

```csharp
IBookingStore store = new FileBookingStore();
INotifier notifier = new ConsoleNotifier();
var service = new BookingService(store, notifier);

service.Book("Lisa", 3);
```

Alla `new` ligger på **ett** ställe, i `Program.cs`, som kallas composition root. Resten av koden vet bara om interface.
</details>

---

## 🟢 Övning 2: Låt containern göra jobbet

Byt ut dina `new` mot en `ServiceCollection`. Registrera `IBookingStore`, `INotifier` och `BookingService`, och hämta tjänsten med `GetRequiredService`.

Byt sedan `ConsoleNotifier` mot en ny `SilentNotifier` som inte skriver något. Hur många rader behövde du ändra, och vilka klasser rörde du inte?

<details>
<summary>Lösningsförslag</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<IBookingStore, FileBookingStore>();
services.AddTransient<INotifier, ConsoleNotifier>();   // byt till SilentNotifier här
services.AddTransient<BookingService>();

using var provider = services.BuildServiceProvider();

var service = provider.GetRequiredService<BookingService>();
service.Book("Lisa", 3);
```

Bytet är **en rad**. `BookingService` och `INotifier` rörs inte alls.
</details>

---

## 🟡 Övning 3: Livstider

Containern kan skapa objekt med tre livstider:

| Livstid | Betyder |
|---|---|
| `Transient` | ny instans varje gång någon ber om en |
| `Scoped` | en instans per scope (i webben: per förfrågan) |
| `Singleton` | en enda instans för hela appen |

**Uppgift**
1. Registrera en klass `Cart` med `Guid Id` som `Scoped`. Skapa två scope och hämta en `Cart` från varje. Är `Id` samma eller olika? Hämta två gånger i *samma* scope. Samma eller olika?
2. Gör samma sak med `Transient` och `Singleton`. Fyll i en tabell med dina observationer.

<details>
<summary>Lösningsförslag</summary>

```csharp
var services = new ServiceCollection();
services.AddScoped<Cart>();
using var provider = services.BuildServiceProvider();

using var scope1 = provider.CreateScope();
using var scope2 = provider.CreateScope();

var a = scope1.ServiceProvider.GetRequiredService<Cart>();
var b = scope1.ServiceProvider.GetRequiredService<Cart>();
var c = scope2.ServiceProvider.GetRequiredService<Cart>();

Console.WriteLine(a.Id == b.Id); // True, samma scope
Console.WriteLine(a.Id == c.Id); // False, olika scope
```

Transient: alltid olika. Scoped: samma inom ett scope, olika mellan scope. Singleton: alltid samma.
</details>

---

## 🔴 Övning 4: Fällan (captive dependency)

En butik har en `Checkout` som ska finnas i hela appen (`Singleton`) och som använder en kunds `Cart` (`Scoped`).

```csharp
public class Cart { public Guid Id { get; } = Guid.NewGuid(); }

public class Checkout
{
    private readonly Cart _cart;
    public Checkout(Cart cart) { _cart = cart; }
    public Guid CartId => _cart.Id;
}
```

**Uppgift**
1. Registrera `Cart` som `Scoped` och `Checkout` som `Singleton`. Hämta `Checkout`. Vems korg använder kassan, och byts den någonsin ut?
2. Bygg om providern med `ValidateScopes = true` och `ValidateOnBuild = true`. Vad säger .NET?
3. Hur löser du det på riktigt? Skriv ner två sätt och när du väljer vilket.

<details>
<summary>Lösningsförslag</summary>

1. Kassan får en egen korg som lever lika länge som kassan, alltså hela appen. Den tillhör ingen kund och byts aldrig ut. Den långlivade har "fångat" den kortlivade. Det syns inte som ett fel, det bara ger fel beteende.
2. ```csharp
   var provider = services.BuildServiceProvider(new ServiceProviderOptions
   {
       ValidateScopes = true,
       ValidateOnBuild = true
   });
   ```
   .NET kastar `Cannot consume scoped service 'Cart' from singleton 'Checkout'` direkt, redan när providern byggs.
3. (a) Gör `Checkout` `Scoped` så att den följer kundens livstid. (b) Låt kassan ta emot korgen som *parameter* i sin metod i stället för i konstruktorn, så att den inte behöver hålla i den. Välj (a) när kassan hör ihop med en förfrågan, och (b) när den måste vara delad.
</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
