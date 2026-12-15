# Ankshopen: Repository, test doubles, Factory och Singleton

Koden från [lektion 10](../../notes/14_repository_uow_test_doubles.md) och [lektion 11](../../notes/15_factory_och_singleton.md). Samma webbshop för begagnade gummiankor som i [`duckshop_tdd`](../duckshop_tdd/), nu med kassa, order och lager.

**Blazor-sidan byggs inte här.** I den riktiga webbshopen är Blazor bara ett tunt lager som visar `Cart`, `Order` och priserna. Det är domänlogiken i `DuckShop/` vi testar, aldrig Blazor-komponenter.

## Kom igång

Du behöver .NET 10 SDK.

```bash
dotnet test
```

Verkligt resultat när exemplet skapades (2026-12-14):

```
Passed!  - Failed: 0, Passed: 31, Skipped: 2, Total: 33
```

De två överhoppade är singleton-demon, avstängd med flit (se steg 6).

## Innehåll

| Mapp / fil | Lektion | Vad |
|---|---|---|
| `Orders/IOrderRepository.cs`, `InMemoryOrderRepository.cs`, `JsonFileOrderRepository.cs` | 10 | Samma kontrakt, två lagringar |
| `Orders/UnitOfWork.cs`, `IStockRepository.cs` | 10 | Order och lager, allt eller inget |
| `Checkout/CheckoutService.cs` | 10 | Kassan, med fyra beroenden som byts i testerna |
| `Checkout/IPaymentGateway.cs`, `IClock.cs`, `IConfirmationSender.cs` | 10 | Det som pratar med omvärlden |
| `CouponFactory.cs` | 11 | Alla kuponger skapas på ett ställe |
| `Settings/GlobalSettings.cs` | 11 | Singleton-fällan |
| `Settings/ShopSettings.cs`, `FreeShippingRule.cs` | 11 | Samma sak, med inställningarna injicerade |

Testerna:

| Fil | Vad |
|---|---|
| `OrderRepositoryContract.cs` | Kontraktstester, skrivna en gång |
| `InMemoryOrderRepositoryTests.cs`, `JsonFileOrderRepositoryTests.cs` | Samma tester mot två implementationer |
| `CheckoutServiceTests.cs` | Dummy, stub, fake, mock och spy, markerade i koden |
| `UnitOfWorkTests.cs` | Allt eller inget |
| `CouponFactoryTests.cs` | Factory |
| `FreeShippingRuleTests.cs` | Injicerade inställningar och `AddSingleton` |
| `SingletonTrapDemoA.cs`, `SingletonTrapDemoB.cs` | Fällan, avstängd med `Skip` |

## Steg för steg

### 1. Först: listan i kassan

Så här såg den första versionen ut. Den finns inte kvar, men koden är kort:

```csharp
public sealed class CheckoutService
{
    public List<Order> Orders { get; } = [];   // här bor ordrarna, för alla

    public Order Checkout(Cart cart) { /* ... */ Orders.Add(order); return order; }
}
```

Det fungerar, men kassan vet nu *var* ordrarna bor, och testerna måste titta i en lista.

### 2. Repositoryt

`IOrderRepository` med `Add`, `All`, `Find`. `InMemoryOrderRepository` är första implementationen. `CheckoutService` tar emot interfacet i konstruktorn.

### 3. Kontraktstester

`OrderRepositoryContract` är en abstrakt testklass. Två små klasser ärver den och säger bara hur ett repository skapas. Samma fyra tester körs mot minnet och mot en JSON-fil. Kör dem, och byt sedan implementationen i `CheckoutService` utan att röra ett enda test.

### 4. Test doubles

`CheckoutServiceTests` använder alla fem sorterna. Läs kommentarerna vid varje fält och test.

### 5. Unit of Work

`UnitOfWork` samlar en order och en lagerförändring och genomför dem tillsammans. Test 3 visar att ett fel i lagret lämnar *allt* orört.

### 6. Factory och Singleton

`CouponFactory` är lektion 11. Singleton-fällan: ta bort `Skip` i **både** `SingletonTrapDemoA.cs` och `SingletonTrapDemoB.cs` och kör `dotnet test` flera gånger. B blir ibland röd och ibland grön, utan att någon ändrat koden. Verkligt resultat när vi provade (sex körningar i rad): fyra röda, två gröna. Det varierar, och det är poängen.

Sätt tillbaka `Skip` efteråt.

## Gör det själv

1. Lägg till en tredje implementation av `IOrderRepository` (till exempel en som skriver en rad per order i en textfil). Lägg bara till en testklass som ärver `OrderRepositoryContract`. Går kontraktstesterna gröna är den utbytbar.
2. Skriv en `FakePaymentGateway` som nekar betalningar över 2 000 kr. Jämför med `payments.Charge(...).Returns(...)`.
3. Lägg till en ny kupongkod i `CouponFactory`, och skriv testet först.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
