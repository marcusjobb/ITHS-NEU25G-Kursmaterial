---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# Byt lagringen, behåll testerna

**Lektion 10: Repository, Unit of Work och test doubles**

Marcus Ackre Medina · ITHS · NEU25G · tors 17 dec fm

![bg right:40% w:420](res/anka_repository.png)

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 51: `03_tdd_och_designmonster/notes/14_repository_uow_test_doubles.md`

All kod från idag: `examples/duckshop_monster/`. Kopiera därifrån, inte från skärmen.

---

# Förmiddagen

| Tid | Vad |
|---|---|
| 09:00 | Repetition: utan att titta |
| 09:15 | Ankshopen ska ta betalt: problemet |
| 09:25 | **Live: byt lagringen, samma tester** |
| 09:50 | Test doubles: dummy, stub, fake, spy, mock |
| 10:00 | Rast |
| 10:15 | Live: NSubstitute |
| 10:45 | Unit of Work, och varför EF Core redan har ett |
| 11:15 | Övning, i par |
| 11:50 | Exit ticket |

Eftermiddagen: *Factory och Singleton*.

---

# Repetition: utan att titta

Fem minuter, ingen tittar på någon annan.

1. Ett test har **98 procent täckning** och ingen `Assert`. Vad har du lärt dig om täckning?
2. Vilka tre steg har TDD, och vad får du *inte* göra i det gröna steget?
3. I ping-pong-katan: vem skriver vad, och när byter ni?
4. Varför ska du se ett nytt test **rött** innan du litar på det?
5. **Labb 1:** vilket test var svårast att skriva? Ofta för att koden pratar med något annat. Hold that thought.

---

# Svar

1. Täckning mäter vad som **kördes**, inte vad som **kontrollerades**. Hög siffra med dåliga tester är bara en siffra.
2. Röd, grön, städa. I grönt: **minsta möjliga kod**, ingen städning.
3. En skriver testet, den andra koden, och ni byter efter varje varv.
4. Ett test ni aldrig sett rött kan vara grönt av fel skäl.
5. Era egna svar: databas, fil, mejl, klocka, betalning. **Idag löser vi det.**

---

# Ankshopen ska ta betalt

Webbshopen för begagnade gummiankor. Kundvagn, porto och kuponger fungerar. Nu kommer kassan.

Kassan ska:

- räkna ut priset
- **dra pengarna**
- **spara ordern**
- **skicka bekräftelsen**

Blazor-sidan är tunn. **Vi testar domänlogiken, inte Blazor-komponenterna.**

---

# Första versionen

```csharp
public sealed class CheckoutService
{
    public List<Order> Orders { get; } = [];

    public Order Checkout(Cart cart)
    {
        // räkna, betala, ...
        Orders.Add(order);
        return order;
    }
}
```

- Kassan **vet var** ordrarna bor
- Vill vi ha en databas får vi öppna kassan
- Hur testar vi betalningen utan att dra pengar?

---

# Repository

Resten av koden ska veta att ordrar **kan sparas och hittas**. Inte *hur*.

```csharp
public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
    Order? Find(Guid id);
}
```

**Garderoben:** du lämnar jackan, får en bricka. Du vet inte vilken krok den hänger på.

---

# Byt lagringen, behåll testerna

**Live.** Fyra tester, skrivna *en gång*, mot interfacet:

```csharp
public abstract class OrderRepositoryContract
{
    protected abstract IOrderRepository CreateRepository();

    [Fact] public void Add_ThenFind_ReturnsTheSameOrder() { ... }
    // ... tre till
}
```

1. Kör dem mot **minnet**: 4 gröna
2. Lägg till `JsonFileOrderRepository`, **ärv kontraktet**: 8 gröna
3. Öppna filen. Där ligger ordrarna.

---

# Vad bevisade vi?

Två klasser med samma interface har bara samma **signaturer**.

Kontraktstesterna visar att de också **beter sig** likadant.

> Ett repository lovar: *vad du än lägger in kan du hitta igen.* Kontraktstesterna är löftet i körbar form.

![bg right:35% w:320](memes/m-0071.png)

---

# Trade-offs: repository är inte gratis

| Läge | Repository? |
|---|---|
| Byta lagring, enkel fake i test | **Ja** |
| EF Core, bara hämta och spara | Troligen **onödigt**: `DbSet` är ett repository, `DbContext` ett Unit of Work |
| Frågor i domänspråk (`UnpaidOlderThan`) | **Ja**, men specifika metoder |
| `IQueryable` ut ur repositoryt | **Försiktigt**: databasen läcker ut |

**Diskutera i par (3 min):** hade ni lagt ett repository ovanpå EF Core på er LIA?

---

# Test doubles: stuntmän

Kassan har fyra beroenden som pratar med omvärlden:

```csharp
public sealed class CheckoutService(
    IOrderRepository orders,
    IPaymentGateway payments,
    IClock clock,
    IConfirmationSender confirmations)
```

I ett test vill vi inte dra pengar, skicka mejl eller bero på vilken dag det är.

---

# Fem sorter

| Sort | Gör | Ankshopen |
|---|---|---|
| **Dummy** | Skickas med, används aldrig | Allt, när kundvagnen är tom |
| **Stub** | Ger färdiga svar | Klockan: alltid 17 dec |
| **Fake** | Riktig men enkel | `InMemoryOrderRepository` |
| **Spy** | Skriver upp vad som hände | `SpyConfirmationSender` |
| **Mock** | Vi kontrollerar att ett anrop skedde | "Debiterades 1 200 kr, en gång" |

**Stub är indata. Mock är utdata.**

---

# Rast

☕ 15 minuter.

Tänk på under rasten: *vilken av de fem hade ni använt för er LIA-kod?*

---

# NSubstitute

```csharp
private readonly IPaymentGateway payments = Substitute.For<IPaymentGateway>();
private readonly IClock clock = Substitute.For<IClock>();

public CheckoutServiceTests()
{
    clock.Today.Returns(new DateOnly(2026, 12, 17));    // stub
    payments.Charge(Arg.Any<decimal>()).Returns(true);  // stub
}
```

```csharp
payments.Received(1).Charge(1200m);                     // mock
payments.DidNotReceive().Charge(Arg.Any<decimal>());    // mock
```

**Live:** skriv testet "betalningen nekas, ingen order sparas".

---

# Mocka inte allt

- **Mock låser fast *hur*.** Kontrollera beteendet som spelar roll (betalningen), inte tre privata hjälpmetoder
- **Fake före mock** när det går: "finns ordern?" överlever refaktorering, "anropades `Add`?" gör det inte
- **Mocka bara det du äger kontraktet till.** Egna små interface runt tredje part
- **Sju substitut = sju beroenden.** Då är det klassen som är problemet

![bg right:30% w:300](memes/m-0053.png)

---

# Och pyramiden?

Test doubles håller testet i **botten**: snabbt, isolerat, förutsägbart.

`JsonFileOrderRepositoryTests` skriver till disk. Det är ett **integrationstest**, och det är okej: det hör bara hemma högre upp.

Ha båda sorterna, **medvetet**.

---

# Unit of Work: allt eller inget

Ett köp ändrar två saker: **ordern** och **lagret**. Går bara det ena igenom har du en order för en anka som inte finns.

```csharp
unitOfWork.RegisterOrder(order);
unitOfWork.RegisterSale(Ducks.Pirate, 1);
unitOfWork.RegisterSale(Ducks.RareSanta, 2);   // finns bara 1

unitOfWork.Commit();   // kastar: INGET ändras
```

EF Core:s **`DbContext` + `SaveChanges()`** gör exakt det här, i en transaktion.

---

# Övning, i par

**45 minuter.** Se `exercises/14_repository_ovningar.md`.

🟢 Kör kontraktstesterna. Vilken sorts double är det? Kupongen som går ut idag. Ingen bekräftelse om betalningen nekas.

🟡 Skriv en egen fake. Utöka kontraktet med `Delete`, test först.

🔴 Samma anka två gånger i ett Unit of Work. Repository eller `DbContext`?

*Gröna först.*

---

# Exit ticket

1. Vad är skillnaden mellan en **stub** och en **mock**?
2. När *skulle du inte* lägga ett repository ovanpå EF Core?
3. Vad bevisar kontraktstesterna som ett vanligt interface inte gör?

**Efter lunch:** Factory och Singleton. Och en fälla som gör testerna flaky.
