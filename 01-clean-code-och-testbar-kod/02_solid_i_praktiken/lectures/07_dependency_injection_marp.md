---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# Dependency injection

**Lektion 7 · Vem sätter ihop allt?**

Marcus Ackre Medina · ITHS · NEU25G · tors 10 dec em

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

`02_solid_i_praktiken/notes/07_dependency_injection.md`

---

# Eftermiddagen

| Tid | Vad |
|---|---|
| 12:00 | DIP, DI och containern: tre olika saker |
| 12:30 | Composition root, för hand och med container |
| 13:00 | Rast |
| 13:15 | Livstider |
| 13:45 | **Den delade varukorgen** |
| 14:15 | Rast |
| 14:30 | **Labb 1** |
| 15:30 | Exit ticket |

---

# Tre saker som låter likadant

| | Vad | Nivå |
|---|---|---|
| **DIP** | Bero på abstraktioner | Princip |
| **DI** | Få beroenden utifrån | Teknik |
| **Container** | Bibliotek som skapar objekten | Verktyg |

DIP utan container: fullt möjligt.
Container utan DIP: ni har sett det på LIA.

---

# Composition root

Ett ställe. Så nära start som möjligt.

```csharp
var calculator = new PriceCalculator([new WeeklyDiscountRule(), new RegularCustomerDiscountRule(), new ChildDiscountRule()]);
var repository = new InMemoryBookingRepository();
var service = new BookingService(calculator, repository, new ConsoleReceiptPrinter());
```

"Pure DI". Ingen magi. Kompilatorn säger till om något saknas.

---

# Med container

```csharp
// Ordningen på reglerna är affärslogik. Den står här, synligt.
services.AddSingleton(_ => new PriceCalculator(
    [new WeeklyDiscountRule(), new RegularCustomerDiscountRule(), new ChildDiscountRule()]));
services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();
services.AddTransient<IReceiptPrinter, ConsoleReceiptPrinter>();
services.AddScoped<BookingService>();
```

Varför inte `IEnumerable<IPriceRule>` från containern?

---

# Livstider

| Livstid | En instans per … | Passar för |
|---|---|---|
| `Singleton` | hela programmet | Tillståndslöst, eller delat med avsikt |
| `Scoped` | scope (HTTP-request) | En användares anrop, `DbContext` |
| `Transient` | varje gång | Små, billiga, tillståndslösa |

---

![bg contain](memes/m-0030.png)

---

# Webbshopen får en varukorg

```csharp
services.AddScoped<BookingCart>();          // en varukorg per gäst
services.AddSingleton<CheckoutService>();   // "den har ju inget eget tillstånd ..."
```

`CheckoutService` har inga egna fält. Bara varukorgen.

Tre gäster, tre egna scopes: Kalle, Pelle, Tjalle.

---

# Kör

```
Kalle   ser i sin varukorg: Kalles stuga
Pelle   ser i sin varukorg: Kalles stuga, Pelles stuga
Tjalle  ser i sin varukorg: Kalles stuga, Pelles stuga, Tjalles stuga
```

## Pelle ser Kalles stuga

I en riktig webbshop: Kalles namn, adress, betalning.

---

# Captive dependency

Singletonen skapas **en** gång. Då får den **en** varukorg.

Den håller den fången resten av programmets liv.

`CheckoutService` hade inget eget tillstånd. Den **höll i någon annans**.

---

# En rad som räddar dig

```csharp
services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
```

```
Cannot consume scoped service 'BookingCart' from singleton 'CheckoutService'.
```

Fel vid **start**, på din dator. Inte dataläckage i produktion.

ASP.NET: på i Development. **Av i Production.**

---

# Tumregeln

**En tjänst får aldrig leva längre än något den beror på.**

```csharp
services.AddScoped<CheckoutService>();
```

```
Kalle   ser i sin varukorg: Kalles stuga
Pelle   ser i sin varukorg: Pelles stuga
Tjalle  ser i sin varukorg: Tjalles stuga
```

---

# Labb 1

**SOLID och TDD, i par.**

Kursmål 1–9, 11–16, 18, 19, 21 · VG1

Beskrivning och datum: Classroom

---

# Exit ticket

1. DIP, DI, container: en mening var
2. Vad är en captive dependency?
3. Varför räcker det inte med `ValidateScopes` i Development?

Fredag: handledning på Discord 09–16.
