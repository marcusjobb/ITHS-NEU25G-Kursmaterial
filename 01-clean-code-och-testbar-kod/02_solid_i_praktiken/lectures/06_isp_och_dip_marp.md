---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# ISP och DIP

**Lektion 6 · Vem beror på vem?**

Marcus Ackre Medina · ITHS · NEU25G · tors 10 dec fm

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

`02_solid_i_praktiken/notes/`

---

# Dagen

| Tid | Vad |
|---|---|
| 09:00 | Utan att titta: S, O, L med egna ord |
| 09:15 | ISP: kiosken i entrén |
| 10:00 | Rast |
| 10:15 | DIP: pilen som vänder |
| 10:45 | Live: testet vi inte kunde skriva i vecka 1 |
| 11:15 | När DIP blir ett interface per klass |
| 11:45 | Exit ticket |
| 12:00 | Lunch, sedan: *DI-containern* och **Labb 1** |

---

# Utan att titta

En mening per bokstav. Inga definitioner från boken.

- **S**: …
- **O**: …
- **L**: …

Bonus: vad hände med kvittot i tisdags?

---

# Kiosken i entrén

Ska visa pris och skapa bokning. Det enda interfacet som finns:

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

Kiosken använder **två** av sju. Vad kostar de andra fem?

---

# Vad kostar de fem?

- **Test:** din fake har fem `throw new NotImplementedException()`
- **Bygg:** bokföringsexporten ändras, kiosken byggs om
- **Säkerhet:** kiosken i entrén kan i princip anropa `GetAllBookings`

---

# ISP

**Dela interfacet efter vem som använder det.**

```csharp
public interface IPriceQuote
{
    decimal CalculatePrice(BookingRequest request);
}

public interface IBookingCreator
{
    Booking Book(string guestName, BookingRequest request);
}
```

SRP delar **implementationen** efter vem som ändrar.
ISP delar **gränssnittet** efter vem som använder.

---

# DIP

Pelles `Boka` → `static List<string>` och `Console`

**Logiken beror på detaljerna.**

1. Högnivå ska inte bero på lågnivå. Båda beror på abstraktioner.
2. Abstraktionen **ägs av den som behöver den**, inte av detaljen.

---

# BookingService

```csharp
public Booking Book(string guestName, BookingRequest request)
{
    var booking = new Booking(guestName, request, priceCalculator.Calculate(request));
    repository.Save(booking);
    receiptPrinter.Print(booking);
    return booking;
}
```

Vet inte om det är lista, databas eller fil.
Vet inte om kvittot hamnar i konsolen, en skrivare eller ett mejl.

---

# Live: testet från vecka 1

```csharp
var repository = new InMemoryBookingRepository();
var printer = new SilentReceiptPrinter();
var service = new BookingService(new PriceCalculator([new WeeklyDiscountRule()]), repository, printer);

var booking = service.Book("Kalle", new BookingRequest(RoomType.Standard, DateTime.Parse("2026-12-07"), 2, false));

Assert.Equal(1790m, booking.Price);
Assert.Single(repository.GetAll());
```

Ingen konsol. Ingen delad lista. `Assert.Single` fungerar i **vilken ordning som helst**.

---

# DIP överdrivet

Ett interface per klass, "ifall vi byter"?

- En fil till
- Ett hopp till i *Go to definition*
- En abstraktion som bara speglar klassen

`PriceCalculator` fick **inget** interface. Varför?

> Abstrahera bort det som är långsamt, osäkert eller kan bytas ut. Inte allt.

---

# Exit ticket

1. Skillnaden mellan SRP och ISP, en mening
2. Vem äger `IBookingRepository`, och varför spelar det roll?
3. Varför fick `PriceCalculator` inget interface?

Efter lunch: **vem sätter ihop allt?**
