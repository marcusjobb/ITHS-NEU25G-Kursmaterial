# Övningar: ISP och DIP (lektion 6)

Repetera gärna först: SOLID-animationerna (små gränssnitt och bero på löften) finns på https://marcusjobb.github.io/YRGO-CLO26-Portal/solid-guide.html

Gör övningarna i ordning. 🟢 är klassrumsövningar, 🟡 och 🔴 är extra.

---

## 🟢 Övning 1: Kiosken med för stort interface (ISP)

Fjällstugans kiosk har ett enda stort interface. Alla maskiner måste implementera allt, även det de inte kan.

```csharp
public interface IKioskMachine
{
    void PrintTicket(string name);
    bool ScanTicket(string code);
    void TakePayment(decimal amount);
    void RefundPayment(decimal amount);
    void PrintReceipt(decimal amount);
}

public class SelfServiceKiosk : IKioskMachine
{
    public void PrintTicket(string name) => Console.WriteLine($"Biljett till {name}");
    public bool ScanTicket(string code) => code.StartsWith("FJ");
    public void TakePayment(decimal amount) => Console.WriteLine($"Betalat {amount} kr");
    public void RefundPayment(decimal amount) => Console.WriteLine($"Återbetalat {amount} kr");
    public void PrintReceipt(decimal amount) => Console.WriteLine($"Kvitto {amount} kr");
}

// Entrégrinden kan bara skanna. Titta vad den tvingas göra:
public class EntranceGate : IKioskMachine
{
    public void PrintTicket(string name) => throw new NotImplementedException();
    public bool ScanTicket(string code) => code.StartsWith("FJ");
    public void TakePayment(decimal amount) => throw new NotImplementedException();
    public void RefundPayment(decimal amount) => throw new NotImplementedException();
    public void PrintReceipt(decimal amount) => throw new NotImplementedException();
}
```

**Uppgift**
1. Vad händer om någon anropar `TakePayment` på en `EntranceGate`? Vilken annan princip bryts på köpet? (Tips: lektion 5.)
2. Dela upp `IKioskMachine` i små interface där varje klass bara beror på det den använder.
3. Låt `EntranceGate` implementera bara det den kan. Skriv ett xUnit-test som skannar en biljett via `EntranceGate`.

<details>
<summary>Lösningsförslag</summary>

```csharp
public interface ITicketPrinter { void PrintTicket(string name); }
public interface ITicketScanner { bool ScanTicket(string code); }
public interface IPaymentTaker { void TakePayment(decimal amount); void RefundPayment(decimal amount); }
public interface IReceiptPrinter { void PrintReceipt(decimal amount); }

public class SelfServiceKiosk : ITicketPrinter, ITicketScanner, IPaymentTaker, IReceiptPrinter
{
    // samma metoder som förut
}

public class EntranceGate : ITicketScanner
{
    public bool ScanTicket(string code) => code.StartsWith("FJ");
}

public class EntranceGateTests
{
    [Fact]
    public void Scans_valid_ticket()
    {
        ITicketScanner gate = new EntranceGate();

        Assert.True(gate.ScanTicket("FJ-123"));
    }
}
```

Det som bröts förutom ISP var LSP: `EntranceGate` kan inte användas där en `IKioskMachine` förväntas utan att kasta. Med små interface kan du inte längre råka be grinden ta betalt, för det går inte att skriva.
</details>

---

## 🟢 Övning 2: Bokningen som skapar allt själv (DIP)

```csharp
public class BookingService
{
    public void Book(string guest, int nights)
    {
        var store = new FileBookingStore();       // skriver till en fil
        var notifier = new ConsoleNotifier();     // skriver till konsolen

        store.Save($"{guest};{nights}");
        notifier.Send($"Bokat {nights} nätter för {guest}");
    }
}
```

**Uppgift**
1. Varför går det inte att testa `BookingService` utan att röra en fil?
2. Skapa interface `IBookingStore` och `INotifier`. Låt `BookingService` få dem i konstruktorn (dependency injection).
3. Skriv ett xUnit-test med två fejkar (`FakeBookingStore`, `FakeNotifier`) som kontrollerar att både `Save` och `Send` anropades med rätt text.

<details>
<summary>Lösningsförslag</summary>

```csharp
public interface IBookingStore { void Save(string line); }
public interface INotifier { void Send(string message); }

public class BookingService
{
    private readonly IBookingStore _store;
    private readonly INotifier _notifier;

    public BookingService(IBookingStore store, INotifier notifier)
    {
        _store = store;
        _notifier = notifier;
    }

    public void Book(string guest, int nights)
    {
        _store.Save($"{guest};{nights}");
        _notifier.Send($"Bokat {nights} nätter för {guest}");
    }
}

public class FakeBookingStore : IBookingStore
{
    public List<string> Saved { get; } = new();
    public void Save(string line) => Saved.Add(line);
}

public class FakeNotifier : INotifier
{
    public List<string> Sent { get; } = new();
    public void Send(string message) => Sent.Add(message);
}

public class BookingServiceTests
{
    [Fact]
    public void Book_saves_and_notifies()
    {
        var store = new FakeBookingStore();
        var notifier = new FakeNotifier();
        var service = new BookingService(store, notifier);

        service.Book("Lisa", 3);

        Assert.Equal("Lisa;3", Assert.Single(store.Saved));
        Assert.Equal("Bokat 3 nätter för Lisa", Assert.Single(notifier.Sent));
    }
}
```

Koden beror nu på löften (interface), inte på filer och konsol. Det är **DIP**. Att klassen *får* dem i konstruktorn är **DI**.
</details>

---

## 🟡 Extra: När blir DIP överdesign?

Du har ett litet konsolprogram på 50 rader som skriver ut dagens datum. Ska det ha en `IClock`, en `IConsoleWriter` och en container? Skriv fem meningar: när är ett interface värt sin kostnad, och när är det bara mer kod att läsa? Ta med ett exempel från er egen LIA.

## 🔴 Extra: Hitta brotten

Ta en klass ur ett tidigare projekt. Lista alla `new` inuti den som skapar ett beroende, och alla `static` som den anropar. Vilka av dem skulle du lyfta ut, och vilka låter du vara? Motivera.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
