---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# OCP och LSP

**Lektion 5 · När en regel ljuger**

Marcus Ackre Medina · ITHS · NEU25G · tis 8 dec em

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

All kod från idag finns i notes.

---

# Eftermiddagen

| Tid | Vad |
|---|---|
| 12:00 | OCP: regler som klasser, testerna från vecka 1 live |
| 12:35 | **Kvittot** |
| 12:55 | Rast |
| 13:05 | LSP och kontraktstester |
| 13:35 | Två sätt att laga det (fortsätter i notes) |
| 13:50 | Exit ticket |
| 14:00 | Slut (TimeEdit) |

---

# OCP

Bertrand Meyer, 1988: **öppen för utökning, stängd för ändring.**

Lägg det som **varierar** bakom en abstraktion.

```csharp
public interface IPriceRule
{
    string Name { get; }
    decimal Apply(decimal total, BookingRequest request);
}
```

Rabatterna varierar. Att summera nätter och köra regler gör det inte.

---

# En regel, en klass

```csharp
public class ChildDiscountRule : IPriceRule
{
    private const decimal DiscountPerChildAndNight = 100m;

    public string Name => "Barnrabatt";

    public decimal Apply(decimal total, BookingRequest request) =>
        total - request.Children * request.Nights * DiscountPerChildAndNight;
}
```

```csharp
foreach (var rule in rules)
{
    total = rule.Apply(total, request);
}
```

Sportlovsrabatt? **En ny klass.** `PriceCalculator` rörs inte.

---

# Ordningen försvann inte

Den **flyttade**. Nu står den på ett ställe, synligt:

```csharp
new PriceCalculator([new WeeklyDiscountRule(), new RegularCustomerDiscountRule()]);
```

Live: karakteriseringstesterna från vecka 1, mot helt ny struktur.

```
Passed!  - Failed: 0, Passed: 5
```

---

# Receptionen vill ha ett kvitto

"Visa vad gästen sparade på varje rabatt."

```csharp
decimal after = rule.Apply(total, request);
lines.Add(new ReceiptLine(rule.Name, total - after));
```

Och marknad har en idé: **jultillägg**, +20 % 20–31 december.

"Det är ju också en prisregel. Interfacet finns redan!"

---

![](memes/m-0050.png)

---
# Familjen Andersson

Två barn, stammisar, familjestugan, en vecka från 23 december.

Jultillägget: **en ny klass.** Inget annat ändrat. Kompilerar.

OCP fungerar *perfekt*.

---

# Kvittot

```
Grundpris: 9712,50
Jultillägg: Du sparade -1942,50 kr
Veckorabatt: Du sparade 1165,50 kr
Stammisrabatt: Du sparade 150,00 kr
Barnrabatt: Du sparade 1400,00 kr
Att betala: 8939,50
```

## Du sparade −1 942,50 kr

Priset är rätt. **Kvittot ljuger.**

---

# LSP

Barbara Liskov, 1987: en subtyp ska fungera **överallt** där bastypen fungerar.

Inte en regel om signaturer. Det kollar kompilatorn redan.

En regel om **beteende**: vad lovar typen?

`SavingsReport` antog: *en regel höjer aldrig priset.*
Var stod det? **I en kommentar.**

---

# Kontraktstest

Samma test, mot **alla** implementationer:

```csharp
[Theory]
[MemberData(nameof(Discounts))]
public void Discount_NeverIncreasesPrice(IPriceRule rule)
{
    var request = new BookingRequest(RoomType.Standard, DateTime.Parse("2026-12-23"), 7, true, Children: 1);
    Assert.True(rule.Apply(10000m, request) <= 10000m, $"{rule.Name} höjde priset");
}
```

```
Failed ... (rule: ChristmasSurchargeRule)  Jultillägg höjde priset
```

---

# Två sätt att laga det (15 min, fortsätt i notes)

**A. Ändra kontraktet:** "prisjustering", kvittot hanterar båda håll

**B. Dela typen:**

```csharp
/// <summary>En prisregel som aldrig höjer priset.</summary>
public interface IDiscountRule : IPriceRule { }
```

Kvittot tar bara `IDiscountRule`. Kompilatorn säger nej till jultillägget.

Vilken väljer ni? **Vad beror det på?**

---

![bg contain](memes/m-0073.png)

---

# Exit ticket

1. Skillnaden mellan en typs **signatur** och dess **kontrakt**
2. Ett kontrakt i er LIA-kod som bara stod i en kommentar (eller ingenstans)
3. Kan `ChildDiscountRule` ge ett negativt pris?

Torsdag: **ISP, DIP och dependency injection.**
