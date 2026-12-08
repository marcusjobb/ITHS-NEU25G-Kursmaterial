---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# 🎄 OCP och LSP

**Lektion 5 · SOLID I**

Marcus Ackre Medina · ITHS · NEU25G · tis 8 dec em

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 50: `02_solid_i_praktiken/notes/11_ocp_lsp_tomten.md`

---

# Dagen

| Tid | Vad |
|---|---|
| 12:00 | Exit tickets från förmiddagen, muntligt |
| 12:15 | OCP: raketer |
| 12:45 | Övning: lägg till en regel |
| 13:00 | Rast |
| 13:15 | LSP: presentkortet som inte väger något |
| 13:45 | Kontraktstest, och sammanfattning |
| 14:00 | Slut (TimeEdit) |

---

# Tomtens inslagning

```csharp
public decimal WrappingCost(Gift gift) => gift.Type switch
{
    GiftType.Doll => 5m,
    GiftType.Train => 12m,
    GiftType.Book => 3m,
    _ => throw new InvalidOperationException("Ingen regel")
};
```

Tomten: *"Vi ska göra raketer."*

**Vad måste ändras?**

---

# Varje ny leksak öppnar koden

Metoden är testad och fungerar.

Men för att lägga till en raket måste vi **öppna den**.

Varje ny leksak är en ny chans att förstöra de gamla.

---

# Reglerna som klasser

```csharp
public interface IWrappingRule
{
    bool AppliesTo(Gift gift);
    decimal Cost(Gift gift);
}

public sealed class RocketRule : IWrappingRule
{
    public bool AppliesTo(Gift gift) => gift.Type == GiftType.Rocket;
    public decimal Cost(Gift gift) => 25m + gift.WeightKg;
}
```

Ny klass. En rad där reglerna sätts ihop. Inget annat rörs.

---

# OCP kan överdrivas

Varje abstraktion är en **gissning**.

Tumregel: abstrahera vid **tredje varianten**.

Tomten hade tre leksakstyper och en fjärde på väg.

![bg right:35% w:320](res/tomte_vettskramd.png)

---

# LSP: ett löfte

> Där koden förväntar sig en bastyp ska **vilken subtyp som helst** fungera.

Det räcker inte att det kompilerar.

```csharp
public interface IPresent
{
    string Name { get; }
    decimal WeightKg { get; }
}
```

**Löftet:** alla presenter har en vikt.

---

# Presentkortet

```csharp
public sealed class GiftCard(string name) : IPresent
{
    public string Name => name;
    public decimal WeightKg =>
        throw new NotSupportedException("Ett presentkort väger inget.");
}
```

Det kompilerar. Vad händer här?

```csharp
Sleigh.TotalWeight(presents);
```

---

# Två sätt att laga det

**A. Håll kontraktet:** ett kort väger `0m`.

**B. Ändra kontraktet:** dela i `IPresent` (namn) och `IWeighable` (vikt).

| | Passar när |
|---|---|
| A | noll är ett ärligt svar |
| B | det inte finns något rimligt värde |

---

# Kontraktet som test

```csharp
[Theory]
[MemberData(nameof(Presents))]
public void WeightKg_NeverThrowsAndIsNotNegative(IPresent present) =>
    Assert.True(present.WeightKg >= 0m);
```

När en ny sorts present läggs till körs samma test mot den.

**LSP som ett test.**

---

# Hemma

Läs `11_ocp_lsp_tomten.md`. Övningarna står där.

🟢 `RocketRule` och testet först
🟡 Kontraktstest för `Cost`
🔴 LSP-brott i .NET:s egna klasser

**Torsdag: ISP, DIP och DI. Labb 1 ut.**
