# Factory och Singleton: övningar

Ankshopen, [`duckshop_monster`](../examples/duckshop_monster/). Läsmaterialet står i [15_factory_och_singleton.md](../notes/15_factory_och_singleton.md). Börja på 🟢. Gult och rött är extra.

> Du behöver ingen lärare. Har du löst något annorlunda än lösningsförslaget är det inte fel.

---

## 🟢 1. Hitta det som borde vara en fabrik

Vilket av de här tre fallen är starkast kandidat för en factory, och varför?

**A.** `new Cart()` skrivs på ett enda ställe, i kassan.

**B.** `new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31))` står i kassan, på adminsidan och i fyra tester.

**C.** `new DiscountCalculator()` står på två ställen, och klassen har inga argument och inget tillstånd.

<details>
<summary>Lösningsförslag</summary>

**B.** Kupongens regler (procent, minimum, utgångsdatum) är kunskap som sprids. Ändras en regel måste du hitta alla fyra ställena. A är ett enda ställe, där behövs ingen fabrik. C är en tillståndslös klass utan argument, och det gör inget att den skapas på två ställen.

Tumregel: **kunskapen om *hur* något skapas** är det som sprids, inte själva ordet `new`.

</details>

## 🟢 2. Lägg till en kupong med test först

Kunden vill ha en ny kupong: `ANKA15`, 15 procent, minsta köp 300 kr, giltig till och med 28 februari 2027. Skriv testet i `CouponFactoryTests` *först* (rött), lägg sedan till kupongen i `CouponFactory`.

<details>
<summary>Lösningsförslag</summary>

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

I `CouponFactory`, en rad i `switch`:

```csharp
"ANKA15" => new Coupon("ANKA15", Percent: 15, MinimumOrder: 300m, ExpiresOn: new DateOnly(2027, 2, 28)),
```

Märk att *ingen annan kod* behövde ändras. Det är poängen med att ha allt på ett ställe.

</details>

## 🟢 3. Singleton eller inte?

Vilka av de här är en bra idé som klassisk Singleton (`static Instance`)? Motivera kort.

1. `GlobalSettings.Instance` med ett skrivbart fält `FreeShippingFrom`.
2. `StringComparer.Ordinal`.
3. `Cart.Current`, en statisk kundvagn i Blazor Server.
4. `SystemClock.Instance`, klockan.
5. `OrderRepository.Instance` som alla når direkt.

<details>
<summary>Lösningsförslag</summary>

1. **Nej.** Skrivbar delad state, går inte att byta i test, ger flaky tester.
2. **Ja.** Oföränderlig, inga beroenden, inget att dela fel.
3. **Absolut inte.** I Blazor Server delas den av alla besökare. De skulle dela kundvagn.
4. **Diskutabelt.** Själva instansen har inget tillstånd, men den pratar med omvärlden (klockan) och måste kunna bytas i tester. Använd `IClock` och injicera.
5. **Nej.** Ett repository pratar med lagring, och testerna måste kunna byta det.

Frågan att ställa: *kan jag byta ut den i ett test, och delar jag något som ändras?*

</details>

## 🟢 4. Se fällan själv

Öppna `SingletonTrapDemoA.cs` och `SingletonTrapDemoB.cs`. Ta bort `Skip = ...` i båda och kör `dotnet test` minst sex gånger. Räkna hur många gånger det blir rött. Sätt tillbaka `Skip` efteråt.

<details>
<summary>Lösningsförslag</summary>

Hos oss: fyra röda av sex. Hos dig kan det bli annorlunda, och det är själva poängen: testerna är exakt desamma, ingen kod ändras mellan körningarna, och resultatet varierar. Det som delas är `GlobalSettings.Instance`, och xUnit kör olika testklasser samtidigt. Ett sådant test kallas flaky.

</details>

---

## 🟡 5. Injicera inställningarna

`SingletonFreeShippingRule` hämtar sin gräns ur `GlobalSettings.Instance`. `FreeShippingRule` tar `ShopSettings` i konstruktorn. Skriv en `[Theory]` för den injicerade varianten med tre rader: gräns 100 och köp 300, gräns 500 och köp 300, gräns 500 och köp 500.

<details>
<summary>Lösningsförslag</summary>

```csharp
[Theory]
[InlineData(100, 300, true)]
[InlineData(500, 300, false)]
[InlineData(500, 500, true)]   // gränsen: från och med
public void IsFree_DependsOnTheInjectedLimit(int limit, int subtotal, bool expected)
{
    var rule = new FreeShippingRule(new ShopSettings(limit));

    Assert.Equal(expected, rule.IsFree(subtotal));
}
```

Alla tre rader kan köras samtidigt, i vilken ordning som helst, utan att störa varandra. Det är vad du får när inställningarna kommer in utifrån.

</details>

## 🟡 6. En fabrik som har ett beroende

Skriv `ExpiringCouponFactory` som omsluter `CouponFactory` och tar `IClock`. Den ska returnera `null` om kupongen redan gått ut idag. Testa med en stub för klockan: `JULANKA10` den 31 december (gäller) och den 1 januari (gått ut).

<details>
<summary>Lösningsförslag</summary>

```csharp
public sealed class ExpiringCouponFactory(CouponFactory inner, IClock clock)
{
    public Coupon? Create(string code)
    {
        Coupon? coupon = inner.Create(code);
        return coupon is not null && coupon.ExpiresOn >= clock.Today ? coupon : null;
    }
}
```

```csharp
[Theory]
[InlineData(2026, 12, 31, true)]
[InlineData(2027, 1, 1, false)]
public void Create_ExpiredCode_ReturnsNull(int year, int month, int day, bool expected)
{
    var clock = Substitute.For<IClock>();
    clock.Today.Returns(new DateOnly(year, month, day));
    var factory = new ExpiringCouponFactory(new CouponFactory(), clock);

    Assert.Equal(expected, factory.Create("JULANKA10") is not null);
}
```

Fabriken är en vanlig tjänst med ett beroende, precis som alla andra, och registreras i DI-containern.

</details>

---

## 🔴 7. Kundvagnen som alla delar

Någon på teamet har skrivit `public static Cart Current { get; } = new();` så att kundvagnen "alltid finns till hands". Tre besökare, Kim, Robin och Sam, handlar samtidigt på webbshopen (Blazor Server). Beskriv vad som händer, och lös det med DI: visa i ett test att två besökare får var sin kundvagn.

<details>
<summary>Lösningsförslag</summary>

Alla tre delar *samma* kundvagn, eftersom alla körs i samma serverprocess. Kim lägger en piratanka i vagnen, Robin ser den och betalar för den, och Sam ser en vagn som tömdes av någon annan. Det är ett riktigt fel, inte bara ett testproblem.

Lösningen: registrera kundvagnen som **scoped**. I Blazor Server är ett scope en användares uppkoppling, så varje besökare får sin egen.

```csharp
[Fact]
public void ScopedCart_GivesEachVisitorTheirOwn()
{
    var services = new ServiceCollection();
    services.AddScoped<Cart>();
    using ServiceProvider provider = services.BuildServiceProvider();

    using IServiceScope visitorA = provider.CreateScope();
    using IServiceScope visitorB = provider.CreateScope();
    visitorA.ServiceProvider.GetRequiredService<Cart>().Add(Ducks.Pirate);

    Assert.True(visitorB.ServiceProvider.GetRequiredService<Cart>().IsEmpty);
    Assert.Same(
        visitorA.ServiceProvider.GetRequiredService<Cart>(),
        visitorA.ServiceProvider.GetRequiredService<Cart>());   // samma besökare, samma vagn
}
```

Notera: testet bygger sin *egen* container. Ingen annan påverkas.

</details>

## 🔴 8. Vilken livstid?

Välj `AddSingleton`, `AddScoped` eller `AddTransient` för vart och ett, och motivera i en mening:

1. `CouponFactory` (ingen state, bara en `switch`)
2. `IClock` (`SystemClock`)
3. `Cart`
4. `IOrderRepository` med EF Core (`DbContext` bakom)
5. `ShopSettings` (oföränderlig record)

<details>
<summary>Lösningsförslag</summary>

1. **Singleton** (eller transient). Inget tillstånd, billig att dela.
2. **Singleton.** Tillståndslös, delas utan problem.
3. **Scoped.** Ett tillstånd *per besökare*.
4. **Scoped.** `DbContext` är scoped, och repositoryt får inte leva längre än det. Singleton skulle ge en *captive dependency*.
5. **Singleton.** Oföränderlig, ingen kan skada den genom att dela.

Reglerna från DI-lektionen: den som håller något med kortare liv än sig själv är en captive dependency.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
