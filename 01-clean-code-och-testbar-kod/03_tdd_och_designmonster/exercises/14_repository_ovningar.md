# Repository, test doubles och Unit of Work: övningar

Ankshopen, [`duckshop_monster`](../examples/duckshop_monster/). Läsmaterialet står i [14_repository_uow_test_doubles.md](../notes/14_repository_uow_test_doubles.md). Börja på 🟢. Gult och rött är extra.

> Du behöver ingen lärare. Har du löst något annorlunda än lösningsförslaget är det inte fel: huvudsaken är att testerna är gröna och att du kan förklara varför.

---

## 🟢 1. Kör kontraktstesterna

Öppna exempelprojektet och kör `dotnet test`. Hur många tester körs mot `InMemoryOrderRepository`, och hur många mot `JsonFileOrderRepository`? Varför är det samma siffra?

<details>
<summary>Lösningsförslag</summary>

Fyra mot varje, åtta tillsammans. Det är samma siffra eftersom testerna står *en gång*, i `OrderRepositoryContract`, och körs mot varje klass som ärver den. Det är poängen: ett repository lovar att bete sig likadant som alla andra.

</details>

## 🟢 2. Vilken sorts test double?

Skriv *dummy*, *stub*, *fake*, *spy* eller *mock* för varje rad:

1. `clock.Today.Returns(new DateOnly(2026, 12, 17));`
2. `payments.Received(1).Charge(1200m);`
3. `new InMemoryOrderRepository()` som används i stället för en databas.
4. `new SpyConfirmationSender()`, och efteråt `Assert.Equal([order], confirmations.Sent)`.
5. `Substitute.For<IPaymentGateway>()` som skickas med men som ingenting någonsin anropar, eftersom kundvagnen är tom.

<details>
<summary>Lösningsförslag</summary>

1. **Stub:** ger ett färdigt svar.
2. **Mock:** vi kontrollerar att ett anrop skedde.
3. **Fake:** en riktig men förenklad implementation.
4. **Spy:** skriver upp vad som hände, och vi tittar efteråt.
5. **Dummy:** skickas med, används aldrig.

Gränsen mellan stub och mock är den som blandas ihop mest: en stub är *indata* till testet, en mock är en *utdata* du kontrollerar.

</details>

## 🟢 3. Kupongen som går ut idag

Skriv ett test: en kupong som går ut 31 december ska fortfarande gälla *den* dagen. Använd `Substitute.For<IClock>()` så att dagens datum är den 31 december.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void Checkout_CouponExpiringToday_StillApplies()
{
    var clock = Substitute.For<IClock>();
    clock.Today.Returns(new DateOnly(2026, 12, 31));
    clock.Now.Returns(DateTimeOffset.UnixEpoch);

    var payments = Substitute.For<IPaymentGateway>();
    payments.Charge(Arg.Any<decimal>()).Returns(true);

    var service = new CheckoutService(
        new InMemoryOrderRepository(), payments, clock, new SpyConfirmationSender());

    var cart = new Cart();
    cart.Add(Ducks.Giant);   // 349 kr
    var coupon = new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31));

    Order order = service.Checkout(cart, coupon);

    Assert.Equal(35m, order.Discount);   // 10 % av 349 = 34,9, avrundat
}
```

Hade klockan varit den riktiga hade testet gått sönder av sig självt den 1 januari. Det är därför klockan är ett interface.

</details>

## 🟢 4. Ingen bekräftelse om betalningen nekas

Kontrollera med en **mock** att `IConfirmationSender.Send` aldrig anropas om betalningen nekas. Använd `DidNotReceive`.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void Checkout_DeclinedPayment_SendsNoConfirmation()
{
    var payments = Substitute.For<IPaymentGateway>();
    payments.Charge(Arg.Any<decimal>()).Returns(false);
    var confirmations = Substitute.For<IConfirmationSender>();
    var clock = Substitute.For<IClock>();
    clock.Today.Returns(new DateOnly(2026, 12, 17));

    var service = new CheckoutService(new InMemoryOrderRepository(), payments, clock, confirmations);
    var cart = new Cart();
    cart.Add(Ducks.Classic);

    Assert.Throws<PaymentDeclinedException>(() => service.Checkout(cart));

    confirmations.DidNotReceive().Send(Arg.Any<Order>());
}
```

Här är en mock rätt val: *att inget mejl skickas* är själva beteendet vi vill bevisa.

</details>

---

## 🟡 5. Skriv en egen fake

Skriv en `FakePaymentGateway` som godkänner betalningar upp till 2 000 kr och nekar över det. Använd den i ett test där två sällsynta tomteankor (2 400 kr) nekas. Vad är skillnaden mot `payments.Charge(...).Returns(false)`?

<details>
<summary>Lösningsförslag</summary>

```csharp
private sealed class FakePaymentGateway : IPaymentGateway
{
    public bool Charge(decimal amount) => amount <= 2000m;
}

[Fact]
public void Checkout_OrderOver2000_IsDeclinedByTheFake()
{
    var clock = Substitute.For<IClock>();
    clock.Today.Returns(new DateOnly(2026, 12, 17));
    clock.Now.Returns(DateTimeOffset.UnixEpoch);
    var service = new CheckoutService(
        new InMemoryOrderRepository(), new FakePaymentGateway(), clock, new SpyConfirmationSender());
    var cart = new Cart();
    cart.Add(Ducks.RareSanta, 2);   // 2 400 kr

    Assert.Throws<PaymentDeclinedException>(() => service.Checkout(cart));
}
```

Skillnaden: stubben svarar likadant på *allt* du ber den om. Fakens svar följer en regel, så ett test kan ge både godkänt och nekat beroende på beloppet, utan att du ändrar uppsättningen. Fake är mer arbete att skriva men tål refaktorering bättre.

</details>

## 🟡 6. Utöka kontraktet: `Delete`

Lägg till `bool Delete(Guid id)` i `IOrderRepository`. **Skriv kontraktstesten först** (rött), och implementera sedan i båda repositories. Två test: ta bort en befintlig order (true, och den går inte längre att hitta) och ta bort okänt id (false).

<details>
<summary>Lösningsförslag</summary>

Kontraktstester, i `OrderRepositoryContract`:

```csharp
[Fact]
public void Delete_ExistingOrder_RemovesItAndReturnsTrue()
{
    IOrderRepository repository = CreateRepository();
    Order order = TestOrders.Create();
    repository.Add(order);

    bool removed = repository.Delete(order.Id);

    Assert.True(removed);
    Assert.Null(repository.Find(order.Id));
}

[Fact]
public void Delete_UnknownId_ReturnsFalse()
{
    IOrderRepository repository = CreateRepository();

    Assert.False(repository.Delete(Guid.NewGuid()));
}
```

Minnet:

```csharp
public bool Delete(Guid id) => orders.RemoveAll(order => order.Id == id) > 0;
```

Filen:

```csharp
public bool Delete(Guid id)
{
    List<Order> orders = Load();
    bool removed = orders.RemoveAll(order => order.Id == id) > 0;
    File.WriteAllText(path, JsonSerializer.Serialize(orders));
    return removed;
}
```

Båda testen körs nu mot båda implementationerna, och du skrev dem bara en gång.

</details>

---

## 🔴 7. Samma anka två gånger i ett Unit of Work

Det finns två piratankor i lager. Du registrerar `RegisterSale(Ducks.Pirate, 1)` och sedan `RegisterSale(Ducks.Pirate, 2)` i samma Unit of Work. Var och en för sig ryms i lagret, men tillsammans blir det tre. Skriv ett test som visar vad som borde hända, och kontrollera att `UnitOfWork.Commit` klarar det. Varför är det en bra anledning att summera per anka i `Commit`?

<details>
<summary>Lösningsförslag</summary>

```csharp
[Fact]
public void Commit_SameDuckTwiceInOneCommit_IsSummedBeforeChecking()
{
    var orders = new InMemoryOrderRepository();
    var stock = new InMemoryStockRepository(new Dictionary<Product, int> { [Ducks.Pirate] = 2 });
    var unitOfWork = new UnitOfWork(orders, stock);
    unitOfWork.RegisterSale(Ducks.Pirate, 1);
    unitOfWork.RegisterSale(Ducks.Pirate, 2);   // totalt 3, det finns 2

    Assert.Throws<InvalidOperationException>(() => unitOfWork.Commit());

    Assert.Equal(2, stock.Available(Ducks.Pirate));   // ingenting ändrades
}
```

`Commit` grupperar försäljningarna per produkt (`GroupBy`) och kontrollerar *summan*. Kontrollerade man varje försäljning för sig skulle båda passera (1 av 2 går bra, och 2 av 2 går också bra, eftersom lagret ännu inte ändrats). Felet skulle upptäckas först när den andra `Remove` körs, mitt i genomförandet, när hälften redan är ändrat. Kontrollera allt först, ändra sedan.

</details>

## 🔴 8. Repository eller `DbContext`?

Ankshopen byter till EF Core. Teamet är oense: *"Behåll `IOrderRepository`"* eller *"använd `DbContext` direkt i `CheckoutService`"*. Skriv tre argument för varje sida, och avgör sedan vilken du hade valt för den här shopen och varför.

<details>
<summary>Lösningsförslag</summary>

**För att behålla repositoryt:**
- Kassan förblir enkel att testa med en fake, utan EF i testet.
- Frågorna får domännamn (`UnpaidOlderThan(days)`) i stället för LINQ överallt.
- Vill vi byta lagring, eller isolera databasen, finns sömmen redan.

**För `DbContext` direkt:**
- `DbSet` *är* ett repository och `DbContext` ett Unit of Work. Ett eget lager ovanpå vidarebefordrar bara anrop.
- Mindre kod att underhålla, och full tillgång till EF:s funktioner (Include, spårning).
- Tester kan köras mot EF Cores in-memory eller SQLite-provider, så en fake behövs inte.

Det finns inget rätt svar. En rimlig avvägning för en liten shop: börja med `DbContext` direkt, och inför ett repository när du får ett *konkret* skäl (en komplicerad fråga som återkommer, eller ett behov av att byta lagring). Det viktiga är att du kan motivera. "Alla gör så" räknas inte.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
