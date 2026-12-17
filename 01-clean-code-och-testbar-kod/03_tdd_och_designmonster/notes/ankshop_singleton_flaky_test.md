# Demo: Singleton som gör testerna flaky

Vi vill att alla ska dela samma inställningar. Då gör vi en Singleton, eller hur? En enda instans, globalt åtkomlig, enkelt.

Fällan: när inställningarna går att **ändra** delar alla tester på samma tillstånd. Två tester som körs samtidigt trampar varandra på tårna, och ibland blir ett rött utan att någon ändrat koden. Ett sådant test kallas **flaky**.

Den här demon har fyra delar: fällan, lösningen, ett förtydligande om ordet `AddSingleton`, och en annan variant av samma fel i Blazor.

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `GlobalSettings.cs`

Den klassiska Singletonen: privat konstruktor, en statisk `Instance`.

```csharp
namespace AnkSingleton;

// Klassisk Singleton: exakt en instans, global ingång. Och föränderlig, vilket är det som ställer till det.
public sealed class GlobalSettings
{
    private GlobalSettings() { }

    public static GlobalSettings Instance { get; } = new();

    public decimal FreeShippingFrom { get; set; } = 500m;
}
```

Problemet står i sista raden: `set`. Instansen är en, men värdet kan ändras av vem som helst.

## `SingletonFreeShippingRule.cs`

En regel som använder Singletonen:

```csharp
namespace AnkSingleton;

// Dolt beroende: konstruktorn avslöjar inte att regeln behöver inställningar.
public sealed class SingletonFreeShippingRule
{
    public bool IsFree(decimal subtotal) => subtotal >= GlobalSettings.Instance.FreeShippingFrom;
}
```

Titta på konstruktorn. Det finns ingen. Inget i klassens yta avslöjar att den behöver inställningar, så beroendet är **dolt**.

## `ShopSettings.cs`

Lösningen börjar med inställningarna som en liten, oföränderlig `record`:

```csharp
namespace AnkSingleton;

public sealed record ShopSettings(decimal FreeShippingFrom);
```

## `FreeShippingRule.cs`

Samma regel, men nu *får* den sina inställningar utifrån:

```csharp
namespace AnkSingleton;

public sealed class FreeShippingRule(ShopSettings settings)
{
    public bool IsFree(decimal subtotal) => subtotal >= settings.FreeShippingFrom;
}
```

Konstruktorn berättar ärligt vad klassen behöver. Varje test kan ge den sina egna inställningar.

## `StaticCart.cs`

Och den fjärde delen, en `static` kundvagn:

```csharp
namespace AnkSingleton;

// "Så slipper jag skicka runt kundvagnen." I Blazor Server delas den av ALLA besökare.
public static class StaticCart
{
    public static List<string> Items { get; } = [];
}
```

Mycket frestande ("så slipper jag skicka runt kundvagnen"). I Blazor Server delas den av **alla besökare**. Anna handlar, och Bo ser hennes piratanka i sin kundvagn.

## `Program.cs`

Programmet kör fällan 300 varv med två parallella "tester", och sedan lösningen:

```csharp
using AnkSingleton;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("--- 1. Fällan: två 'tester' delar GlobalSettings.Instance ---");
const int rounds = 300;
var wrongAnswers = 0;

for (var i = 0; i < rounds; i++)
{
    Parallel.Invoke(
        () => // Test A: sänker gränsen till 100 kr
        {
            GlobalSettings.Instance.FreeShippingFrom = 100m;
            Thread.Sleep(1);
            GlobalSettings.Instance.FreeShippingFrom = 500m;
        },
        () => // Test B: en order på 300 kr ska INTE få fri frakt
        {
            Thread.Sleep(Random.Shared.Next(0, 4)); // "något annat som tar tid", olika långt varje gång
            if (new SingletonFreeShippingRule().IsFree(300m)) Interlocked.Increment(ref wrongAnswers);
        });
}
Console.WriteLine($"Test B fick fel svar {wrongAnswers} av {rounds} gånger. Ingen ändrade koden mellan körningarna.");
Console.WriteLine("Kör om: siffran ändras. Ett test som ibland är rött utan att koden ändrats kallas flaky.");

Console.WriteLine();
Console.WriteLine("--- 2. Lösningen: injicera inställningarna ---");
wrongAnswers = 0;
for (var i = 0; i < rounds; i++)
{
    Parallel.Invoke(
        () => { _ = new FreeShippingRule(new ShopSettings(100m)).IsFree(300m); },
        () =>
        {
            if (new FreeShippingRule(new ShopSettings(500m)).IsFree(300m)) Interlocked.Increment(ref wrongAnswers);
        });
}
Console.WriteLine($"Test B fick fel svar {wrongAnswers} av {rounds} gånger. Varje test har sitt eget objekt.");

Console.WriteLine();
Console.WriteLine("--- 3. AddSingleton: samma ord, annat begrepp ---");
var services = new ServiceCollection();
services.AddSingleton(new ShopSettings(500m));
services.AddSingleton<FreeShippingRule>();
using var provider = services.BuildServiceProvider();

var first = provider.GetRequiredService<FreeShippingRule>();
var second = provider.GetRequiredService<FreeShippingRule>();
Console.WriteLine($"Samma instans varje gång? {ReferenceEquals(first, second)} (containern bestämmer det, inte klassen)");

using var otherProvider = new ServiceCollection()
    .AddSingleton(new ShopSettings(100m))
    .AddSingleton<FreeShippingRule>()
    .BuildServiceProvider();
Console.WriteLine($"Ett test med egen container: 300 kr fri frakt? {otherProvider.GetRequiredService<FreeShippingRule>().IsFree(300m)}. Den första containern: {first.IsFree(300m)}.");

Console.WriteLine();
Console.WriteLine("--- 4. Blazor Server: en static kundvagn delas av alla besökare ---");
StaticCart.Items.Add("Piratanka");   // Anna handlar
Console.WriteLine($"Bo öppnar sidan och ser i 'sin' kundvagn: {string.Join(", ", StaticCart.Items)}");
Console.WriteLine("Fråga om all static som innehåller data som ändras: VEM DELAR DEN HÄR?");
```

Kör flera gånger. Siffran på fel svar ändras mellan körningarna i del 1, och är alltid noll i del 2. Det är flaky i praktiken.

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

**Singleton som mönster** (klassen själv ser till att det bara finns en) är sällan en bra idé. **Singleton som livslängd** (`AddSingleton` i DI-containern: containern ser till att det bara finns en) är helt vanligt och oftast fint. Samma ord, två olika saker.

Tumregel: *Vem delar den här?* Är svaret "alla", och värdet kan ändras, ska du stanna upp.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
