---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# TDD i par

**Lektion 9 · Testlista, fake it, buggen först**

Marcus Ackre Medina · ITHS · NEU25G · tis 15 dec em

![bg right:40% w:420](res/anka_tdd.png)

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

`03_tdd_och_designmonster/notes/13_tdd_red_green_refactor.md`

Koden: `examples/duckshop_tdd/`

---

# Eftermiddagen

| Tid | Vad |
|---|---|
| 12:00 | Läxan: rytmen kan ni. Vad är nytt idag? |
| 12:10 | **Testlistan** och portot, live |
| 12:45 | Rast |
| 13:00 | Fake it och triangulering. **Testerna är specifikationen** |
| 13:30 | Buggen först |
| 13:45 | Kata i par: rabattkupongen, ping-pong |
| 15:00 | Rast |
| 15:15 | Labb 1: testlista för er egen kod |
| 15:50 | Exit ticket |

---

# Ni kan rytmen

Red, green, refactor har ni gjort i läxan. Idag lägger vi till tre verktyg:

1. 📝 **Testlistan**: se hela uppgiften innan första testet
2. 🎭 **Fake it** och triangulering
3. 🐛 **Buggen först**

Och vi gör det **i par**.

---

# Kunden i gummiankshopen

> *"Under 500 gram kostar frakten 39 kronor. Upp till 2 kilo 69. Tyngre 129. Och köper man för 500 kronor eller mer är det fri frakt."*

**Innan ni skriver ett test: skriv en lista.**

Två minuter, i par. Vad ska fungera?

---

# Testlistan

- 100 g, litet köp → 39
- 501 g → 69
- 2 001 g → 129
- köp på 500 kr → 0
- noll gram → kastar

Listan visar hela uppgiften, låter er välja **nästa** test (inte det som lockar mest) och går att fylla på under vägen.

Gränsfallen (500 och 501) kom ur *listan*, inte ur koden.

---

# Fake it

🔴

```csharp
Assert.Equal(39m, new ShippingCalculator().Calculate(100, 100m));
```

🟢 Det enklaste som kan fungera:

```csharp
public decimal Calculate(int weightGrams, decimal subtotal) => 39m;
```

> *"They said, 'Babe, you gotta fake it 'til you make it,' and I did."*
> Taylor Swift

Vi låtsas tills ett test tvingar oss att **bli** det.

---

# Triangulering

🔴 501 gram ska kosta 69. Fusket räcker inte längre.

🟢

```csharp
weightGrams <= 500 ? 39m : 69m
```

🔴 2 001 gram: 129. 🟢 `switch`.

🔵 Magiska tal får namn. Tre `Fact` blir en `Theory`.

**Testerna drog fram koden. Vi gissade den inte.**

---

# Testerna är specifikationen

Vi har en testlista som körbar kod, och **ingen** implementation.

Ge `ShippingCalculatorTests.cs` till en AI. Inget annat.

> *"Gör alla de här testerna gröna. Ändra inte testerna."*

Vänta. Kör `dotnet test`.

🟢

**Vem skrev kravet?**

---

# Och om testerna är dåliga?

Då blir koden fel, men fel på ett sätt som **visar vad som saknades**.

Tänk er att testlistan saknade "fri frakt":

- AI:n (eller en kollega) har ingen aning om att den regeln finns
- Allt är grönt
- Kunden får betala frakt på en beställning på 800 kr

Testlistan är **jobbet**. Koden är det lätta.

---

# Buggen först

Kund:

> *"Jag hade JULANKA10 som gäller till 31 december. Jag handlade den 31:a och fick ingen rabatt!"*

Frestelsen: öppna koden och leta.

**Gör inte det. Skriv testet som återskapar buggen.**

🔴 Rött: buggen bekräftad, och vi vet att testet fångar den.
🟢 Fixa.

*Fixar du först vet du aldrig om testet hade fångat den.*

---

# Ping-pong

1. **A** skriver ett test. 🔴
2. **B** skriver koden. 🟢
3. Byt. **B** skriver nästa test.
4. Städa tillsammans. 🔵

Ingen kan hoppa över "rött". Båda är hela tiden med.

![bg right:35% w:320](memes/m-0071.png)

---

# Kata: rabattkupongen

`DiscountCalculator.Calculate(coupon, subtotal, today)`

1. Kupongens procent av varorna (10 % av 400 = 40)
2. Under minsta köp: 0
3. Sista giltiga dagen gäller, dagen efter: 0
4. Avrunda till hela kronor, halvor uppåt (205 kr, 10 %: 21)

**Börja med en gemensam testlista.** 45 minuter. `exercises/13_tdd_ovningar.md`

---

# Övningar

🟢 Testlista för portot. Vilket steg är det? Fake it. Lönar TDD här?

🟡 Kata: rabattkupongen. Nytt krav: tak på rabatten (100 kr).

🔴 Buggen först. Rött av rätt skäl.

*Gröna först.*

---

# När TDD inte lönar sig

| Läge | Varför |
|---|---|
| Du utforskar och vet inte hur lösningen ser ut | Gränssnittet ändras tre gånger |
| Blazor-sidans layout | Svårt att uttrycka som test |
| Engångsskript | Testet kostar mer än skriptet |
| Mest anrop till tredjepartsbibliotek | Du testar biblioteket |

**Bra användning:** en bugg du kan återskapa.

---

# Labb 1

**Deadline sön 20 dec 23:59.** Tester är med i bedömningen.

Nästa 45 minuter, i par:

1. Skriv en **testlista** för en regel i er egen kod.
2. Ta det första testet. Se det rött.
3. Grönt. Städa.
4. Fråga om ni fastnar.

---

# Exit ticket

1. Vad är fördelen med en testlista framför att bara börja?
2. Varför ska testet som återskapar en bugg vara rött *före* fixen?
3. Fake it: varför är det okej att skriva kod som är "fel"?

**Torsdag:** Repository och test doubles. Samma tester ska vara gröna när vi byter ut kundvagnens lista mot ett repository.
