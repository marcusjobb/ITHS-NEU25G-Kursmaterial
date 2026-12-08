# Lektion 6: ISP och DIP, eller vem beror på vem?

I tisdags delade vi upp Pelles kod efter vem som bestämmer över den (SRP), gjorde prisreglerna utbyggbara (OCP) och såg ett kvitto ljuga för att en regel bröt ett kontrakt ingen skrivit ner (LSP). Två bokstäver kvar. Båda handlar om **beroenden**: vad en klass vet om, och vad den tvingas veta om.

Kom ihåg frågan från vecka 1 som vi lät ligga: testerna anropar `Boka`, som skriver till en statisk lista och till konsolen. Idag löser vi den.

## ISP: ingen ska tvingas bero på det den inte använder

Fjällstugan ska få en incheckningskiosk i entrén. Kiosken behöver kunna visa ett pris och skapa en bokning. Det enda interfacet som finns i systemet ser ut så här:

```csharp
public interface IBookingSystem
{
    decimal CalculatePrice(BookingRequest request);
    Booking Book(string guestName, BookingRequest request);
    void Cancel(Booking booking);
    void PrintReceipt(Booking booking);
    void ExportToAccounting(DateTime month);
    void SendReminderEmail(Booking booking);
    IReadOnlyList<Booking> GetAllBookings();
}
```

Kiosken använder två av sju metoder. Ändå beror den på alla sju. Det märks på tre sätt:

- **Testa kiosken:** din fake måste implementera `ExportToAccounting` och `SendReminderEmail`, med `throw new NotImplementedException()` i varje metod du inte bryr dig om.
- **Ändra bokföringsexporten:** kiosken byggs om, trots att den aldrig rör bokföring.
- **Säkerhet:** kiosken i entrén har nu, i princip, tillgång till `GetAllBookings`. Alla gästers bokningar.

Den sista punkten brukar väcka folk. ISP handlar inte bara om bekväma tester.

Interface Segregation Principle säger: **dela interfacet efter vem som använder det**.

```csharp
public interface IPriceQuote
{
    decimal CalculatePrice(BookingRequest request);
}
```

```csharp
public interface IBookingCreator
{
    Booking Book(string guestName, BookingRequest request);
}
```

Kiosken får bara de två. Bokföringen får sitt eget. En och samma klass kan implementera alla, men ingen användare ser mer än den behöver.

Märker du släktskapen med SRP? SRP delar *implementationen* efter vem som ändrar den. ISP delar *gränssnittet* efter vem som använder det.

## DIP: bero på abstraktioner

Pelles `Boka` gjorde tre saker direkt: räknade, la till i en `static List<string>`, och skrev till `Console`. Det betyder att affärslogiken (bokningen) beror på detaljer (en lista i minnet, en konsol). Vill du byta lagring till en databas måste du ändra bokningslogiken. Vill du testa bokningslogiken får du konsolutskrifter och en lista som växer mellan testerna.

Dependency Inversion Principle säger:

1. Högnivåmoduler ska inte bero på lågnivåmoduler. Båda ska bero på abstraktioner.
2. Abstraktionerna ska inte bero på detaljer. Detaljerna ska bero på abstraktionerna.

"Inversion" syftar på att pilen vänder. Förut pekade bokningen på listan. Nu pekar både bokningen och listan på ett interface, och interfacet **ägs av bokningen**: det beskriver vad bokningen behöver, inte vad listan råkar kunna.

Två abstraktioner, en för varje aktör från tisdagen:

```csharp
public interface IBookingRepository
{
    void Save(Booking booking);
    IReadOnlyList<Booking> GetAll();
}
```

```csharp
public interface IReceiptPrinter
{
    void Print(Booking booking);
}
```

Och bokningstjänsten, som ersätter Pelles `Boka`:

```csharp
public class BookingService
{
    private readonly PriceCalculator priceCalculator;
    private readonly IBookingRepository repository;
    private readonly IReceiptPrinter receiptPrinter;

    public BookingService(PriceCalculator priceCalculator, IBookingRepository repository, IReceiptPrinter receiptPrinter)
    {
        this.priceCalculator = priceCalculator;
        this.repository = repository;
        this.receiptPrinter = receiptPrinter;
    }

    public Booking Book(string guestName, BookingRequest request)
    {
        var booking = new Booking(guestName, request, priceCalculator.Calculate(request));
        repository.Save(booking);
        receiptPrinter.Print(booking);
        return booking;
    }
}
```

`BookingService` vet inte om bokningarna hamnar i en lista, en databas eller en fil. Den vet inte om kvittot skrivs till konsolen, en skrivare eller ett mejl. Den vet bara vad den behöver.

Detaljerna, i var sin fil:

```csharp
public class InMemoryBookingRepository : IBookingRepository
{
    private readonly List<Booking> bookings = new();

    public void Save(Booking booking) => bookings.Add(booking);

    public IReadOnlyList<Booking> GetAll() => bookings;
}
```

```csharp
public class ConsoleReceiptPrinter : IReceiptPrinter
{
    public void Print(Booking booking) =>
        Console.WriteLine($"Bokat: {booking.GuestName} {booking.Price:N2} kr");
}
```

## Testet vi inte kunde skriva i vecka 1

Nu kan bokningslogiken testas utan konsol och utan delad lista. En tyst kvittoskrivare i testprojektet räcker:

```csharp
public class SilentReceiptPrinter : IReceiptPrinter
{
    public List<Booking> Printed { get; } = new();

    public void Print(Booking booking) => Printed.Add(booking);
}
```

```csharp
public class BookingServiceTests
{
    [Fact]
    public void Book_SavesBookingAndPrintsReceipt_WithoutConsoleOrSharedList()
    {
        var repository = new InMemoryBookingRepository();
        var printer = new SilentReceiptPrinter();
        var service = new BookingService(new PriceCalculator([new WeeklyDiscountRule()]), repository, printer);

        var booking = service.Book("Kalle", new BookingRequest(RoomType.Standard, DateTime.Parse("2026-12-07"), 2, false));

        Assert.Equal(1790m, booking.Price);
        Assert.Single(repository.GetAll());
        Assert.Single(printer.Printed);
    }
}
```

Varje test får sin egen lista. `Assert.Single` fungerar oavsett i vilken ordning testerna körs. I vecka 1 hade samma test berott på hur många andra tester som redan hade kört `Boka`.

## DIP kan också överdrivas

Ett interface per klass, "ifall vi byter implementation", är en av de vanligaste formerna av överdesign i .NET-projekt. Om det bara finns en implementation, och det inte finns något skäl att testa utan den, kostar interfacet mer än det ger: en fil till, ett hopp till i "Go to definition", och en abstraktion som bara speglar klassen.

Lägg märke till att `PriceCalculator` *inte* har fått ett interface. Den har inga sidoeffekter, den pratar inte med disk eller nätverk, och den går att testa som den är. Gränsen drogs där det finns något att skydda sig mot: lagring och utskrift.

> Abstrahera bort det som är långsamt, osäkert eller kan bytas ut. Inte allt.

## Övning: dra gränserna

🟢 Rita beroendena i Pelles ursprungliga `Boka` och i `BookingService` som pilar. Åt vilket håll pekar pilen mellan bokningslogiken och listan i varje version?

🟡 Skriv en `FileBookingRepository` som sparar bokningar som JSON i en fil. Vad behöver ändras i `BookingService`?

🔴 Kiosken ska kunna avboka, men bara bokningar som skapats i kiosken samma dag. Hur skulle du utforma interfacet? Vem äger regeln "samma dag"?

<details>
<summary>Lösningsförslag</summary>

🟢 I Pelles version pekar pilen från bokningslogiken till `List<string>` och `Console`. I `BookingService` pekar både `BookingService` och `InMemoryBookingRepository` på `IBookingRepository`. Pilen från detaljen (listan) går nu *uppåt*, mot abstraktionen. Det är inversionen.

🟡 Ingenting i `BookingService` behöver ändras. Det är hela poängen. Det som ändras är var tjänsten sätts ihop (nästa lektion). En enkel version:

```csharp
using System.Text.Json;

public class FileBookingRepository : IBookingRepository
{
    private readonly string path;

    public FileBookingRepository(string path)
    {
        this.path = path;
    }

    public void Save(Booking booking)
    {
        var all = GetAll().Append(booking).ToList();
        File.WriteAllText(path, JsonSerializer.Serialize(all));
    }

    public IReadOnlyList<Booking> GetAll() =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(path)) ?? []
            : [];
}
```

Hela filen skrivs om vid varje bokning. Det duger för en övning, inte för produktion.

🔴 Ett förslag: ett eget interface `IKioskCancellation` med `Cancel(Booking booking)`. Regeln "samma dag, skapad i kiosken" är affärslogik och hör hemma i en klass som implementerar det interfacet, inte i kioskens användargränssnitt. Den klassen behöver veta *när* bokningen skapades och *var*, vilket `Booking` inte vet idag. Det är en bra sak att upptäcka: ett nytt krav visade att modellen saknar information. Andra lösningar med ett tydligt resonemang är lika rätta.

</details>

## Frågor att fundera på

- Vad är skillnaden mellan SRP och ISP?
- Vem äger `IBookingRepository`: bokningslogiken eller lagringen? Varför spelar det roll?
- Varför fick `PriceCalculator` inget interface?

Fortsättning: [Lektion 7: Dependency injection](07_dependency_injection.md)

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
