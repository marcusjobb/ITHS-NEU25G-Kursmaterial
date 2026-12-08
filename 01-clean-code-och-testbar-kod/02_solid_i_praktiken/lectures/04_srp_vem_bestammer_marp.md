---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# SRP: vem bestämmer över koden?

**Lektion 4 · SOLID I**

Marcus Ackre Medina · ITHS · NEU25G · tis 8 dec fm

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 02: `02_solid_i_praktiken/notes/`

---

# Dagen

| Tid | Vad |
|---|---|
| 09:00 | Utan att titta: vad var 15 kronor? |
| 09:15 | SOLID på en slide, och varför ni inte ska rabbla den |
| 09:30 | SRP: vem ringer? |
| 10:00 | Rast |
| 10:15 | Övning: vem ringer om din LIA-kod? |
| 11:00 | Barnrabatten, första försöket |
| 11:30 | När SRP går för långt |
| 12:00 | Sedan: *OCP och LSP*, till 14:00 |

---

# Utan att titta

I chatten eller på lapp:

1. Varför blev ett test rött i fredags?
2. Vad är skillnaden mellan refaktorering och buggfix?
3. Vad är ett karakteriseringstest?

---

# SOLID

| | Princip | Löser |
|---|---|---|
| S | Single Responsibility | Ändringar som krockar |
| O | Open/Closed | Ändringar som sprider sig |
| L | Liskov Substitution | Subtyper som ljuger |
| I | Interface Segregation | Beroenden man inte bad om |
| D | Dependency Inversion | Logik fastlåst i detaljer |

Ni kan rabbla dem. Den här veckan: **vilket problem**, och **när de gör skada**.

---

# "En klass ska göra en sak"

Vad är *en sak*?

- Boka en stuga?
- Räkna ut ett pris?
- Multiplicera med 1,25?

> "A module should be responsible to one, and only one, actor."
> Robert C. Martin, *Clean Architecture* (2017)

**Vem ringer när koden måste ändras?**

---

# Vem ringer om Pelles `Boka`?

| Del | Vem ringer? | Ändring |
|---|---|---|
| Priser och rabatter | **Ekonomi** | "Barnrabatt från 1 jan" |
| `Console.WriteLine` | **Receptionen** | "Visa vad gästen sparade" |
| `bokningar.Add(...)` | **IT/drift** | "Vi flyttar till databas" |

Tre aktörer, en metod. Tre sätt att förstöra för någon annan.

---

# Övning: vem ringer? (45 min)

Par. Ta en klass från LIA eller eget projekt (från minnet, pseudokod).

1. Lista de publika metoderna
2. Skriv för varje metod: **vem ringer** om den behöver ändras?
3. Hur många aktörer? Skulle du dela? **Var?**

Två par redovisar. Vi jämför **resonemang**, inte svar.

---

# Barnrabatten

Ekonomi: **100 kr per barn och natt.**

```csharp
if (request.Nights >= 7) total *= 0.9m;          // veckorabatt
if (request.IsRegularCustomer) total -= 150m;     // stammisrabatt
total -= request.Children * request.Nights * 100m; // barnrabatt
```

Testerna från vecka 1: gröna. SRP: uppfyllt, bara ekonomi ändrar här.

**Klara?** Tänk ett halvår framåt.

---

![bg contain](memes/m-0070.png)

---

# När SRP går för långt

`PriceForNightCalculator`, `WeekendSurchargeApplier`, `WeeklyDiscountChecker` …

Tolv klasser, en metod var. Öppna alla tolv för att förstå ett pris.

> Dela när två aktörer ändrar samma kod.
> Dela inte bara för att du kan.

---

# Exit ticket

1. Din egen definition av SRP, utan ordet "sak"
2. En klass från LIA med fler än en aktör
3. Vad händer med `PriceCalculator` när nästa kampanj kommer?

Efter lunch: **OCP och LSP**, och ett kvitto som ljuger.
