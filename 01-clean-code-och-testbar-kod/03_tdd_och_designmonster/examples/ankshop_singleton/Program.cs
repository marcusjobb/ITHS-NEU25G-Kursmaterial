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
