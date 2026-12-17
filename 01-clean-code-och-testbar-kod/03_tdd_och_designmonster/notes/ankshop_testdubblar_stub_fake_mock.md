# Demo: testdubbletterna Dummy, Stub, Fake, Spy och Mock

Kassan i ankshopen pratar med fyra saker utanför sig själv: ordrarna, betalningen, klockan och bekräftelsemejlet. I ett test vill vi byta ut dem alla, för vi vill inte debitera riktiga kort eller skicka riktiga mejl varje gång vi kör testerna.

Ersättarna kallas **test doubles** (som en stuntdubbel i film). De finns i fem sorter, och de skiljer sig i *vad de gör för testet*.

| Sort | Gör | Vi frågar den |
|---|---|---|
| **Dummy** | Finns bara för att koden kräver något. Används aldrig. | Ingenting |
| **Stub** | Ger färdiga svar | Ingenting, den är testets *indata* |
| **Fake** | Riktig men förenklad implementation | Hur ser tillståndet ut? |
| **Spy** | Gör sitt jobb och skriver upp vad som hände | Vad hände? |
| **Mock** | Vet vad som *ska* hända och kontrollerar det | Blev rätt anrop gjort? |

Så här kör du projektet: `dotnet run` i projektmappen. Alla filer nedan hör till samma projekt, och tillsammans är de hela koden.

## `Order.cs`

Ordern har id, summa och datum:

```csharp
namespace AnkDoubles;

public record Order(Guid Id, decimal Total, DateOnly Date);
```

## `IOrderRepository.cs`

Fyra interface, ett för varje yttre beroende. Först ordrarna:

```csharp
namespace AnkDoubles;

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
}
```

## `IPaymentGateway.cs`

Betalningen:

```csharp
namespace AnkDoubles;

public interface IPaymentGateway
{
    bool Charge(decimal amount);
}
```

## `IClock.cs`

Klockan. Ett interface för tiden låter oss bestämma vilket datum det är i testet, i stället för att fastna med `DateTime.Now`:

```csharp
namespace AnkDoubles;

public interface IClock
{
    DateOnly Today { get; }
}
```

## `IConfirmationSender.cs`

Bekräftelsen:

```csharp
namespace AnkDoubles;

public interface IConfirmationSender
{
    void Send(Order order);
}
```

## `PaymentDeclinedException.cs`

Ett eget undantag för nekad betalning:

```csharp
namespace AnkDoubles;

public sealed class PaymentDeclinedException() : Exception("Betalningen nekades.");
```

## `CheckoutService.cs`

Klassen vi vill testa. Titta på konstruktorn: alla fyra beroenden kommer utifrån.

```csharp
namespace AnkDoubles;

// Fyra beroenden som pratar med omvärlden. I ett test vill vi byta ut dem alla.
public sealed class CheckoutService(
    IOrderRepository orders,
    IPaymentGateway payments,
    IClock clock,
    IConfirmationSender confirmations)
{
    public Order Checkout(decimal total)
    {
        if (total <= 0) throw new InvalidOperationException("Kundvagnen är tom.");
        if (!payments.Charge(total)) throw new PaymentDeclinedException();

        var order = new Order(Guid.NewGuid(), total, clock.Today);
        orders.Add(order);
        confirmations.Send(order);
        return order;
    }
}
```

Samma konstruktor, en riktig kassa i produktion och en med låtsasdelar i testet. Det är DI och DIP som betalar sig.

## `DummyPaymentGateway.cs`

**Dummy.** Skickas med för att konstruktorn kräver det, men får aldrig användas:

```csharp
namespace AnkDoubles;

// DUMMY: skickas med för att koden kräver det, men får aldrig användas. Används den ändå smäller det.
public sealed class DummyPaymentGateway : IPaymentGateway
{
    public bool Charge(decimal amount) => throw new InvalidOperationException("En dummy ska aldrig anropas!");
}
```

## `StubPaymentGateway.cs`

**Stub.** Ger färdiga svar, och vi väljer själva om betalningen lyckas:

```csharp
namespace AnkDoubles;

// STUB: ger färdiga svar. Testets indata.
public sealed class StubPaymentGateway(bool succeeds) : IPaymentGateway
{
    public bool Charge(decimal amount) => succeeds;
}
```

## `StubClock.cs`

**Stub** igen, men nu för tiden. Klockan står still:

```csharp
namespace AnkDoubles;

// STUB: klockan står still.
public sealed class StubClock(DateOnly today) : IClock
{
    public DateOnly Today => today;
}
```

## `FakeOrderRepository.cs`

**Fake.** En riktig men förenklad implementation, en lista i minnet. Vi kan fråga "finns ordern?":

```csharp
namespace AnkDoubles;

// FAKE: en riktig, men förenklad, implementation. Du kan fråga den "finns ordern?" (tillstånd).
public sealed class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders.ToList();
}
```

## `SpyConfirmationSender.cs`

**Spy.** Skickar inget på riktigt, men skriver upp vad den fick:

```csharp
namespace AnkDoubles;

// SPY: gör sitt jobb och skriver upp vad som hände, så att testet kan titta efteråt.
public sealed class SpyConfirmationSender : IConfirmationSender
{
    public List<Order> Sent { get; } = [];

    public void Send(Order order) => Sent.Add(order);
}
```

## `MockPaymentGateway.cs`

**Mock.** Vi förväntar oss ett visst anrop och kontrollerar att det skedde:

```csharp
namespace AnkDoubles;

// MOCK: vi FÖRVÄNTAR oss ett visst anrop och kontrollerar att det skedde. Testets utdata.
// (NSubstitute gör det här åt dig med payments.Received(1).Charge(1200m).)
public sealed class MockPaymentGateway : IPaymentGateway
{
    private readonly List<decimal> charges = [];

    public bool Charge(decimal amount)
    {
        charges.Add(amount);
        return true;
    }

    public bool ChargedExactlyOnce(decimal amount) => charges.Count == 1 && charges[0] == amount;
    public bool NeverCharged() => charges.Count == 0;
}
```

I riktiga projekt skriver du inte mocken själv. Ett bibliotek som NSubstitute gör det åt dig, som i kommentaren.

## `Program.cs`

Programmet visar varje sort i tur och ordning:

```csharp
using AnkDoubles;

var today = new DateOnly(2026, 12, 17);

Console.WriteLine("--- DUMMY: skickas med men används aldrig ---");
// Tom kundvagn: kassan kastar innan något annat händer, så betalningen får aldrig röras.
var withDummy = new CheckoutService(new FakeOrderRepository(), new DummyPaymentGateway(), new StubClock(today), new SpyConfirmationSender());
try { withDummy.Checkout(0m); }
catch (InvalidOperationException ex) { Console.WriteLine($"Kastade som väntat: {ex.Message} Dummyn rördes aldrig."); }

Console.WriteLine();
Console.WriteLine("--- STUB: ger färdiga svar ---");
var declined = new CheckoutService(new FakeOrderRepository(), new StubPaymentGateway(succeeds: false), new StubClock(today), new SpyConfirmationSender());
try { declined.Checkout(500m); }
catch (PaymentDeclinedException ex) { Console.WriteLine($"Stubben sa nej, så kassan kastade: {ex.Message} (inga riktiga pengar inblandade)"); }

Console.WriteLine();
Console.WriteLine("--- FAKE: enkel riktig implementation, vi frågar om tillstånd ---");
var fakeOrders = new FakeOrderRepository();
var withFake = new CheckoutService(fakeOrders, new StubPaymentGateway(succeeds: true), new StubClock(today), new SpyConfirmationSender());
var order = withFake.Checkout(1200m);
Console.WriteLine($"Finns ordern i fake-repositoryt? {fakeOrders.All().Any(o => o.Id == order.Id)} (datum {order.Date:yyyy-MM-dd}, klockan var en stub)");

Console.WriteLine();
Console.WriteLine("--- SPY: skriver upp vad som hände ---");
var spy = new SpyConfirmationSender();
new CheckoutService(new FakeOrderRepository(), new StubPaymentGateway(succeeds: true), new StubClock(today), spy).Checkout(300m);
Console.WriteLine($"Spionen såg {spy.Sent.Count} bekräftelse, på {spy.Sent[0].Total} kr.");

Console.WriteLine();
Console.WriteLine("--- MOCK: vi kontrollerar att anropet skedde ---");
var mock = new MockPaymentGateway();
new CheckoutService(new FakeOrderRepository(), mock, new StubClock(today), new SpyConfirmationSender()).Checkout(1200m);
Console.WriteLine($"Debiterades exakt en gång med 1200 kr? {mock.ChargedExactlyOnce(1200m)}");

var untouched = new MockPaymentGateway();
try { new CheckoutService(new FakeOrderRepository(), untouched, new StubClock(today), new SpyConfirmationSender()).Checkout(0m); }
catch (InvalidOperationException) { }
Console.WriteLine($"Tom kundvagn: rördes betalningen aldrig? {untouched.NeverCharged()}");

Console.WriteLine();
Console.WriteLine("Stub = INDATA till testet (den svarar). Mock = UTDATA vi kontrollerar (den blev anropad).");
Console.WriteLine("Föredra fake framför mock när du kan: tillstånd överlever en refaktorering, anrop gör det sällan.");
```

De två sista raderna i utskriften är sammanfattningen: *stub = indata, mock = utdata*.

## Hela koden

Hela projektet är filerna ovan, i den ordningen. Skriv av dem en i taget, och kör sedan `dotnet run`.

**Tumregel:** föredra en fake framför en mock när du kan. Ett test som kontrollerar *tillstånd* ("finns ordern?") överlever en refaktorering. Ett test som kontrollerar *anrop* ("anropades `Save` exakt en gång?") går sönder så fort du ändrar hur koden är byggd, trots att den gör rätt sak.

**Terminologi att kunna till tentan:** test double, dummy, stub, fake, spy, mock. Du ska kunna säga vad var och en är, vad den används till, och känna igen den i kod.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
