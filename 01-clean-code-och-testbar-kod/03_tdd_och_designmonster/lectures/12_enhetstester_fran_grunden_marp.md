---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# Tester som håller

**Lektion 8 · Från läxan till riktiga tester**

Marcus Ackre Medina · ITHS · NEU25G · tis 15 dec fm

![bg right:40% w:420](res/anka_testar.png)

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 51: `03_tdd_och_designmonster/notes/12_enhetstester_fran_grunden.md`

Koden: `examples/duckshop_tdd/`

---

# Dagen

| Tid | Vad |
|---|---|
| 09:00 | Repetition och läxan: vad hände? |
| 09:20 | **Täckningens lögn** (live) |
| 09:45 | Ett beteende per test, gränser |
| 10:00 | Rast |
| 10:15 | Överlevande mutanter |
| 10:45 | Övning: era egna tester, 🟢 först |
| 11:30 | Testpyramiden i webbshopen |
| 11:50 | Exit ticket |

Eftermiddagen, 12–16: **TDD i par.**

---

# Repetition: utan att titta

Skriv ner svaren, ett par minuter:

1. Vad är **DIP**, och varför gick en metod som skrev till konsolen och en `static` lista inte att testa?
2. Vad skiljer `[Fact]` från `[Theory]`?
3. Vad betyder **red, green, refactor**? Ett steg per mening.
4. Hur långt har du kommit med **Labb 1**? Vad är nästa steg?

---

# Svar och läxan

1. Bero på abstraktioner. Beroenden kommer in utifrån. Konsol och `static` lista ger ingen isolering.
2. `Fact`: ett scenario. `Theory`: samma test med flera rader indata.
3. Rött: ett test som faller. Grönt: minsta möjliga kod. Städa: refaktorera med gröna tester.
4. Era svar. Tester är med i bedömningen av Labb 1.

**Läxan:** vad var svårast? Vem körde pepparkaksbageriet? Tre minuter i par.

---

# Ny röd tråd

# 🦆 Blazor-webbshop för begagnade gummiankor

Kundvagn. Porto. Rabattkuponger.

Blazor-sidan är **tunn**. All uträkning ligger i `DuckShop`, ett vanligt klassbibliotek: ingen webb, ingen databas, inga webbläsare i testerna.

*Det är SRP i praktiken.*

---

# Butiken

| Regel | Värde |
|---|---|
| Max av samma anka | 5 (de är begagnade) |
| Frakt | ≤ 500 g: 39 kr · ≤ 2 000 g: 69 kr · över: 129 kr |
| Fri frakt | från 500 kr i varor |
| Kupong | procent, minsta köp, giltig *till och med* sista dagen |

```csharp
public static readonly Product Classic = new("Klassisk gul anka", 49m, 120);
public static readonly Product Giant   = new("Gigantanka (lätt skadad)", 349m, 1800);
```

Testdata på ett ställe: `Ducks.cs`.

---

# Ett test. Noll Assert.

```csharp
[Fact]
public void RunsEverythingAndChecksNothing()
{
    var cart = new Cart();
    cart.Add(Ducks.Classic, 2);
    cart.Remove(Ducks.Giant);
    _ = cart.Subtotal;
    // ... shipping, discounts ...
}
```

Gissa täckningen. **Skriv ner en siffra.**

---

# 98 procent. Noll kontroller.

```
line-rate="0.9795"   branch-rate="1"
```

Täckning mäter vad som **kördes**.
Inte vad som **kontrollerades**.

Den är en karta över vad ni *aldrig* testat. Aldrig ett bevis på att koden fungerar.

> "Vi kräver 90 procent täckning."
> Fråga: *av vad?*

---

# Ett beteende per test

```csharp
[Fact]
public void Add_SameDuckTwice_MergesIntoOneLine()
{
    var cart = new Cart();

    cart.Add(Ducks.Classic);
    cart.Add(Ducks.Classic);

    CartItem line = Assert.Single(cart.Items);
    Assert.Equal(2, line.Quantity);
}
```

- En fråga. Båda `Assert` hör ihop.
- "och" i namnet = troligen två tester.
- Ny kundvagn i **varje** test. Aldrig `static`.

---

# Gränser: fem och sex

```csharp
[Theory]
[InlineData(5, true)]    // precis på gränsen
[InlineData(6, false)]   // en för mycket
public void Add_QuantityAroundTheLimit_ThrowsOnlyAbove(...)
```

Och kupongen: **till och med** 31 december.

| Datum | Rabatt? |
|---|---|
| 31 dec | ✅ sista dagen gäller |
| 1 jan | ❌ utgången |

Tvekar ni om kravet: fråga kunden innan ni skriver testet.

---

# Testa beteende, inte implementation

Kundvagnen lagrar en `List<CartItem>`.

Byter vi till `Dictionary<Product, int>`: **inga tester ska behöva ändras.**

Går ett test rött när ni bara flyttat runt inuti koden är det ett **skört** test. Det är så team slutar tro på sina tester.

![bg right:35% w:320](memes/m-0071.png)

---

# Mutationer: hade ni märkt det?

Ändra koden med flit. Går något test rött?

| Ändring | Rött? |
|---|---|
| `subtotal >= 500` till `> 500` | ✅ |
| `<= 500 => 39m` till `< 500` | ✅ |
| `today > ExpiresOn` till `>=` | ✅ |
| `AwayFromZero` till `ToEven` | ✅ |
| `newQuantity > 5` till `>= 5` | ✅ |
| **`Price * Quantity` till `Price`** | **❌ alla gröna** |

---

# En överlevande mutant

Kundvagnen glömmer antalet. **Alla 28 tester är gröna.**

Ingen köper mer än en av samma anka och kontrollerar summan.

```csharp
cart.Add(Ducks.Classic, 3);
Assert.Equal(147m, cart.Subtotal);
```

Fråga före varje lämning:

**"Vilket test hade upptäckt om jag ändrade den här raden?"**

---

# Övning: era egna tester

**45 minuter, i par.** `exercises/12_enhetstester_ovningar.md`

🟢 Täckning och lögnaren. Namn. Gränser med `Theory`.

🟡 Vad är fel på det här testet? Pyramiden. Test som speglar koden.

🔴 **Dödar ni mutanten?** Ändra koden och jaga överlevarna.

*Gröna först. Resten är extra.*

---

# Testpyramiden i webbshopen

```
        /\
       /  \      Webbläsartest: klicka igenom Blazor-sidan. Få.
      /----\
     / Integ \   Kundvagn + databas. Några.
    /--------\
   / Enhetstest\ Cart, ShippingCalculator, DiscountCalculator. Många.
  /------------\
```

Hade räknandet legat **i Blazor-komponenterna** hade varje test behövt en webbläsare.

**Därför är SRP en testfråga.**

---

# Exit ticket

1. Vad mäter testtäckning, och vad mäter den inte?
2. Vilket test hade upptäckt att kundvagnen glömde antalet?
3. Ett test ni skrev i läxan: går det rött av rätt skäl?

**Efter lunch: TDD i par.** Testlista, fake it och buggen först. Portot.
