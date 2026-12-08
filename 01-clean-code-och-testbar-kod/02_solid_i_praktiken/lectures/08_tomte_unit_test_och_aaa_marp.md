---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# 🎅 Vad är ett unit test?

Och varför har vi det?

![w:620](res/spindel_klattrar_ner.png)

Marcus Ackre Medina · ITHS · NEU25G

---

## Det här kan du efter idag

1. Säga **vad** ett unit test är, och **varför** man har det
2. Läsa och skriva ett test med **AAA**
3. Tänka **testet först**: vad ska metoden kunna?

---

## Tomten och spindeln

![w:700](res/tomte_vettskramd.png)

Allt fungerade … tills något oväntat kom in.

**Hur hade tomten kunnat veta det i förväg?**

---

## 1947: den första "buggen"

Harvard, datorn *Mark II*. Något hindrade ett relä.

Det var en **mal**. Den tejpades in i loggboken:

> "First actual case of bug being found."

Ordet *bug* fanns redan, men nu fanns beviset. 🦋

---

## När felet blir dyrt

**Ariane 5, 4 juni 1996:** programkod återanvändes från Ariane 4. Ett tal blev för stort för sin plats, och raketen tappade kursen.

**Mars Climate Orbiter, 1999:** ett lag räknade i *newton*, ett annat i *pound-force*. Farkosten gick förlorad. Siffran som brukar nämnas är cirka 125 miljoner dollar.

Båda gångerna var det ett **antagande som ingen kontrollerade**.

---

## Från handtest till automatiska test

- **Smalltalk:** Kent Beck skrev ett litet testramverk (*SUnit*).
- **1997:** Kent Beck och Erich Gamma byggde *JUnit* till Java, enligt Martin Fowler på ett flyg till en konferens ✈️
- Därefter kom samma idé till andra språk, bland annat **NUnit** till .NET.

Idén kallas **xUnit**. Det är den vi använder, i C#.

---

## Varför testar vi?

- Vi hittar fel **tidigt**, när de är billiga att laga
- Vi törs **ändra** koden, för testerna säger om något gick sönder
- Testet visar **hur koden ska användas**
- Datorn kollar åt oss, **varje gång**

> Ett test är en fråga du ställer till koden *innan* tomten gör det på julafton.

---

## Vad är ett unit test?

Ett litet program som **frågar en liten bit kod** något:

- **En liten bit** = oftast en metod
- **En fråga** = "om jag ger dig det här, får jag då det där?"
- **Svaret** = 🟢 grönt (ja) eller 🔴 rött (nej)

---

## Så pratar kunden

> Om vi antar att **idag är 24 december**,
> så vill jag att det ska stå **0 dagar kvar**
> när jag **frågar kalendern**.

Tre delar:

| Kunden säger | Vi kallar det |
|---|---|
| Om vi antar att … | **Arrange** (förbered) |
| när jag … | **Act** (gör) |
| så vill jag att … | **Assert** (kontrollera) |

---

## AAA i kod

```csharp
[Fact]
public void Is_zero_on_Christmas_Eve()
{
    // Arrange
    var today = new DateOnly(2026, 12, 24);

    // Act
    var days = ChristmasCalendar.DaysUntilChristmasEve(today);

    // Assert
    Assert.Equal(0, days);
}
```

---

## [Fact]

`[Fact]` är en etikett som säger: **det här är ett test.**

- Utan den hoppar testverktyget över metoden
- Metoden måste vara `public`
- Namnet är ett **påstående**: *"Is zero on Christmas Eve"*

---

## Tänk testet först

```
tom metod
  → vad ska den kunna?
    → tester med förväntat resultat
      → kod
        → testa
          → patcha tills det funkar
```

Det här är första steget mot **TDD**. Nästa steg har ett namn: TDD.

---

## 🤔 Förutsäg innan du kör

Innan vi kör testet:

**Blir det rött eller grönt?**

Säg det högt eller skriv ner det. Sedan kör vi.

Att gissa först gör att du **lär dig något** av resultatet.

---

## Nu gör vi det

1. Skapa ett testprojekt bredvid din kod
2. Skriv första testet
3. Se det bli 🟢

Vi går igenom det steg för steg, live.
