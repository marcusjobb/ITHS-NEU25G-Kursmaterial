---
marp: true
theme: nion-dark
paginate: true
footer: "© 2025–2026 Nion Education. Får inte användas av andra skolor utan tillstånd."
---

# Factory och Singleton

**Lektion 11: ett mönster att älska och ett att misstro**

Marcus Ackre Medina · ITHS · NEU25G · tors 17 dec em

![bg right:40% w:420](res/anka_factory.png)

---

# Läsmaterialet

![bg right:40% w:340](res/qr_studeranderepo.png)

**github.com/marcusjobb/ITHS-NEU25G-Kursmaterial**

Vecka 51: `03_tdd_och_designmonster/notes/15_factory_och_singleton.md`

Koden: `examples/duckshop_monster/`

---

# Eftermiddagen

| Tid | Vad |
|---|---|
| 12:00 | Repetition från i förmiddags |
| 12:10 | Kupongen på fem ställen: problemet |
| 12:20 | **Live: Factory** (test först) |
| 12:45 | Rast |
| 13:00 | **Live: Singleton, och fällan** |
| 13:30 | När det blir på riktigt: Blazor Server |
| 13:45 | `AddSingleton` är inte Singleton |
| 14:00 | Övning, i par |
| 15:00 | Rast |
| 15:15 | Labb 1: sista timmarna (deadline sön 23:59) |
| 15:50 | Exit ticket |

---

# Repetition: utan att titta

1. Vilka **fem** sorters test doubles finns, och vilken kontrollerar att ett anrop skedde?
2. Varför är `IClock` ett interface?
3. Vad lovar ett **repository**, och hur bevisar kontraktstesterna det?
4. Vad gör ett **Unit of Work** om ett steg i `Commit` går fel?

---

# Kupongen på fem ställen

`JULANKA10` ska skapas i kassan.

```csharp
var coupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m,
                        ExpiresOn: new DateOnly(2026, 12, 31));
```

Sedan på adminsidan. På kampanjsidan. I testerna.

En vecka senare har någon ändrat minimiordern till **250 kr** på **ett** av ställena.

**Kupongen har nu två olika regler, beroende på var kunden klickar.**

![bg right:30% w:300](memes/m-0071.png)

---

# Problemet har ett namn

**Shotgun Surgery:** en ändring kräver tio filer, och du glömmer en.

Orsaken: kunskapen om *hur en kupong ser ut* ligger utspridd i varje `new`.

Lösningen får sitt namn **nu**:

> **Factory:** ett objekt vars jobb är att skapa andra objekt, på **ett** ställe.

---

# Live: factory, test först

🔴 Kunden vill ha `ANKA15`: 15 procent, minst 300 kr, till 28 februari 2027.

```csharp
[Fact]
public void Create_Anka15_HasThe15PercentRules()
{
    Coupon? coupon = new CouponFactory().Create("anka15");

    Assert.NotNull(coupon);
    Assert.Equal(15, coupon.Percent);
    Assert.Equal(300m, coupon.MinimumOrder);
}
```

🟢 En rad i `switch`. **Ingen annan fil ändras.**

---

# Trade-offs

- **`null` eller undantag?** Fel kod skrivs varje dag av kunder: `null` (eller `Try`) passar bättre. Men den som anropar måste kontrollera
- **`switch` som växer:** tabellen kan flytta till databas eller config. Fabriken läser därifrån
- **Behöver den beroenden?** `IClock` in i konstruktorn. En fabrik är en vanlig tjänst i containern
- **För tidigt?** Ett `new` på ett ställe behöver ingen fabrik. Vänta tills det *sprids*

---

# Rast

☕ 15 minuter.

---

# Singleton, och fällan

Ankshopen har inställningar. Någon tänker: *det finns ju bara en uppsättning. Singleton!*

```csharp
public sealed class GlobalSettings
{
    private GlobalSettings() { }
    public static GlobalSettings Instance { get; } = new();
    public decimal FreeShippingFrom { get; set; } = 500m;
}
```

Två tester, två testklasser, **båda rätt skrivna**.

Kör ensamma: gröna. **Kör tillsammans, flera gånger.**

---

# Flaky

Ett test som ibland är grönt och ibland rött **utan att koden ändrats**.

- xUnit kör olika testklasser **samtidigt**
- Båda delar `GlobalSettings.Instance`
- Test A sänker gränsen. Test B råkar köra just då

Det värsta med flaky tester: **man slutar lita på rött.** Till slut klickar man bara "kör igen".

---

# Varför är det ett problem?

1. **Dolt beroende:** konstruktorn säger inget
2. **Global föränderlig state:** vem ändrade sist?
3. **Går inte att byta i test:** du delar med alla
4. **Bryter DIP:** beror på en konkret global klass

---

# Och i Blazor Server: det blir på riktigt

Alla besökare körs i **samma serverprocess**.

```csharp
public static Cart Current { get; } = new();   // "alltid till hands"
```

Kim lägger en piratanka i vagnen. Robin ser den och betalar. Sam undrar var hans vagn tog vägen.

**Static data som ändras delas av alla kunder samtidigt.**

Fråga om all `static` som innehåller data: *vem delar den här?*

---

# Lösningen: injicera

```csharp
public sealed record ShopSettings(decimal FreeShippingFrom);

public sealed class FreeShippingRule(ShopSettings settings)
{
    public bool IsFree(decimal subtotal) => subtotal >= settings.FreeShippingFrom;
}
```

```csharp
var rule = new FreeShippingRule(new ShopSettings(FreeShippingFrom: 100m));
```

Varje test skapar **sitt eget**. Ett annat test kan ha 500 samtidigt.

---

# Men `AddSingleton` då?

| | Singleton-**mönstret** | `AddSingleton` |
|---|---|---|
| Vad | Klassen ser själv till att den bara finns en gång | En **livstid**: containern delar ut samma instans |
| Nås via | `.Instance`, överallt | Konstruktorn |
| Byta i test | **Nej** | **Ja** |
| Delas mellan tester | **Ja** | **Nej**, varje test bygger sin container |

Samma ord, olika saker. Och minns **captive dependency**: delad state hör inte hemma i en singleton.

---

# När är en klassisk Singleton okej?

Nästan aldrig i din egen kod.

Undantag: **oföränderligt och utan beroenden**, till exempel `StringComparer.Ordinal`.

Ändras objektet, eller pratar det med omvärlden (fil, nät, klocka)? **Injicera.**

> *Kan jag byta ut den här i ett test, och delar jag något som ändras?*

---

# Övning, i par

**45 minuter.** Se `exercises/15_factory_singleton_ovningar.md`.

🟢 Vilket `new` borde bli en fabrik? Lägg till `ANKA15` med test först. Singleton eller inte? Se fällan själv.

🟡 Injicera inställningarna. En fabrik med ett beroende.

🔴 Kundvagnen som alla delar. Vilken livstid?

*Gröna först.*

---

# Labb 1: de sista timmarna

**Deadline sön 20 dec 23:59.** Tester är med i bedömningen.

Sista 45 minuterna: leta i **er egen kod**.

- Finns det `static` som ändras? Vem delar den?
- Finns det `new` av samma sak på flera ställen?
- Finns det en lista som borde ligga bakom ett interface?

Ni behöver inte ändra allt. **Hitta, och skriv ner.**

---

# Exit ticket

1. Vad är skillnaden mellan Singleton-mönstret och `AddSingleton`?
2. Varför blir ett test flaky av en statisk instans?
3. När behöver du *inte* en factory?

**Fredag:** handledning på Discord. Labb 1 lämnas in på söndag.

![bg right:30% w:300](memes/m-0053.png)
