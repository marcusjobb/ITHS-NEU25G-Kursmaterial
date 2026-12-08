---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# 🎅 SRP: vem ringer?

**Lektion 4 · SOLID I**

Marcus Ackre Medina · ITHS · NEU25G · tis 8 dec fm

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 50: `02_solid_i_praktiken/notes/10_srp_tomten.md`

---

# Dagen

| Tid | Vad |
|---|---|
| 09:00 | Tomten har ett problem |
| 09:20 | SOLID på en slide, och varför ni inte ska rabbla den |
| 09:40 | SRP: vem ringer? |
| 10:00 | Rast |
| 10:15 | Övning: vem ringer om din LIA-kod? |
| 11:00 | Dela upp tomtens ordersystem, live |
| 11:30 | När SRP går för långt |
| 12:00 | Sedan: *OCP och LSP*, till 14:00 |

---

# 🎅 Det är december

Beställningarna rasar in. Nissarna skriver etiketter för hand. Släden är redan överlastad.

Tomten säger: *"Gör ordersystemet rent före julafton."*

---

# SOLID, på en slide

| | Princip | Kort |
|---|---|---|
| S | Single Responsibility | Ett skäl att ändras: en aktör |
| O | Open/Closed | Lägg till, utan att öppna det som fungerar |
| L | Liskov Substitution | En subtyp ska hålla basens löften |
| I | Interface Segregation | Ingen ska bero på det den inte använder |
| D | Dependency Inversion | Bero på abstraktioner, inte detaljer |

Vi frågar inte *vad* principerna heter, utan **vilket problem** de löser.

---

# "En klass gör en sak"

Är fel definition.

Att packa ett paket är en sak.
Att skriva en etikett är en sak.
Att räkna kilon är också en sak.

> En modul ska ha **ett skäl att ändras**, och skälet är en **aktör**.
> — Robert C. Martin, *Clean Architecture*

**Fråga: vem ringer om den måste ändras?**

---

# Tomtens första försök

```csharp
public void Process(string child, string gift, double weightKg)
{
    // Släd-chefen: får släden plats?
    if (weightKg > 20) throw new InvalidOperationException("För tungt");

    // Tomtemor: bokföring
    Orders.Add($"{child}: {gift} ({weightKg} kg)");

    // Nissarna: etiketten
    Console.WriteLine($"*** TILL {child.ToUpper()} ***");
}
```

**Vem ringer om raderna ändras?**

---

# Tre aktörer i en metod

| Del | Aktör | Ändring |
|---|---|---|
| Viktgränsen | Släd-chefen | "Nya släden tål 25 kg" |
| `Orders.Add` | Tomtemor | "Spara i en databas" |
| `Console.WriteLine` | Nissarna | "Gran på etiketten" |

När nissarna vill ha en gran öppnar någon samma metod som bestämmer vad släden tål.

![bg right:30% w:300](res/tomte_vettskramd.png)

---

# Övning: vem ringer?

🟢 Ta en klass från LIA eller ett eget projekt. Lista metoderna. Vem ringer om var och en?

🟡 Fyra önskemål från tomten (se notes). Vilken klass ändrar du?

🔴 Vad händer om `Print` kraschar efter `Add`? Vem äger ordningen?

**45 minuter, i par. Rast först.**

---

# Uppdelningen

```csharp
public sealed class GiftOrderService(
    SleighRules sleighRules, IOrderRegister register, ILabelPrinter printer)
{
    public void Process(Gift gift)
    {
        sleighRules.EnsureFits(gift);
        register.Add(gift);
        printer.Print(gift);
    }
}
```

Tre aktörer, tre klasser. Servicen äger **flödet**.

---

# Och nu går det att testa

```csharp
Assert.Throws<InvalidOperationException>(() =>
    service.Process(new Gift("Kalle", GiftType.Train, 25m)));

Assert.Empty(register.Added);
Assert.Empty(printer.Printed);
```

Ingen konsol. Ingen databas. Ingen statisk lista.

---

# SRP kan överdrivas

- Klasser med tre rader och ett flöde som kräver debugger
- Tumregel: dela när **två aktörer** har skäl att ändra samma kod
- Tre metoder för **samma** aktör: oftast bra som den är

![bg right:35% w:320](res/spindel_klattrar_ner.png)

---

# Sedan

**12:00: OCP och LSP**

Tomten vill ha raketer, och ett presentkort som inte väger något.

Läs `10_srp_tomten.md` hemma. Övningarna står där, med lösningsförslag.
