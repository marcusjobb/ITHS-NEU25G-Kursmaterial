# Factory och Singleton

Två mönster, och de har olika rykte. **Factory** är ett av de mest användbara du lär dig i kursen. **Singleton** är det mest missbrukade, och efter den här lektionen vet du varför, och vad du gör i stället.

Vi fortsätter i webbshopen för begagnade gummiankor, och som förra gången: Blazor-sidan är tunn, vi testar domänlogiken. Koden finns i [`duckshop_monster`](../examples/duckshop_monster/).

En regel för hela lektionen: **mönstret får sitt namn efter att problemet visats.** Först problemet, sedan namnet.

## Factory: när `new` sprids

Ankshopen har rabattkuponger. Kassan behöver kunna skapa kupongen `JULANKA10` när kunden skriver in koden:

```csharp
var coupon = new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31));
```

Sedan behöver adminsidan visa samma kupong. Och testet. Och en kampanjsida. En vecka senare har någon ändrat minimiordern till 250 kr på ett av ställena, och nu har kupongen två olika regler beroende på var kunden klickar.

Känner du igen det? Det är **Shotgun Surgery**: en ändring kräver att du öppnar tio filer, och du glömmer en. Orsaken är att kunskapen om *hur en kupong ser ut* ligger utspridd i varje `new`.

### Lösningen har ett namn

Flytta kunskapen till **ett** ställe, en **factory** (fabrik): ett objekt vars jobb är att skapa andra objekt.

```csharp
public sealed class CouponFactory
{
    public Coupon? Create(string code) => code.Trim().ToUpperInvariant() switch
    {
        "JULANKA10" => new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31)),
        "ANKA20" => new Coupon("ANKA20", Percent: 20, MinimumOrder: 500m, ExpiresOn: new DateOnly(2027, 1, 15)),
        "GRATISFRAKT" => new Coupon("GRATISFRAKT", Percent: 0, MinimumOrder: 0m, ExpiresOn: new DateOnly(2027, 1, 31), FreeShipping: true),
        _ => null
    };
}
```

Nu finns reglerna på ett ställe, och det syns direkt när man öppnar filen vilka kuponger som finns. Den som skriver koden i kassan behöver inte veta om minimiordern är 200 eller 250. Hen frågar fabriken.

Vi skrev dessutom in att koden är okänslig för versaler och mellanslag, för det är något alla kunder gör:

```csharp
[Theory]
[InlineData("JULANKA10")]
[InlineData("julanka10")]
[InlineData("  JulAnka10 ")]
public void Create_KnownCode_IsCaseAndSpaceInsensitive(string code)
{
    Coupon? coupon = new CouponFactory().Create(code);

    Assert.NotNull(coupon);
    Assert.Equal("JULANKA10", coupon.Code);
}

[Fact]
public void Create_UnknownCode_ReturnsNull()
{
    Assert.Null(new CouponFactory().Create("FUSKKOD"));
}
```

Det här är den enklaste formen, som ibland kallas *simple factory* eller *factory method*. Böckerna beskriver också *Abstract Factory* (en fabrik som skapar hela familjer av objekt), men det är sällan det du behöver i det vardagliga arbetet.

### Trade-offs

- **Return `null` eller kasta?** Okänd kod är inget fel, det är något som händer varje dag när kunder skriver fel. `null` (eller ett `Try`-mönster) passar bättre än ett undantag. Men då måste den som anropar kontrollera. Det är ett avvägande.
- **`switch` som växer.** Med tio kuponger blir `switch` lång. Då kan tabellen flyttas till en databas eller en config-fil, och fabriken läser därifrån. Det är OCP igen: lägga till utan att öppna det som fungerar.
- **Behöver fabriken beroenden?** Om kuponger skapas utifrån, till exempel, dagens datum, ta in det i konstruktorn (`IClock`), som du lärt dig. Fabriken är en vanlig tjänst som registreras i DI-containern.
- **Gör det inte för tidigt.** Har du **ett** `new` på **ett** ställe behöver du ingen fabrik. Vänta tills det sprids, precis som med repositoryt i förmiddags.

## Singleton: det mönster som ställer till mest

Nu något annat. Ankshopen har inställningar: vid vilket belopp är frakten gratis? Någon tänker: *det finns ju bara en uppsättning inställningar i hela butiken, då gör vi det till en Singleton.*

Klassiskt ser det ut så här:

```csharp
public sealed class GlobalSettings
{
    private GlobalSettings() { }

    public static GlobalSettings Instance { get; } = new();

    public decimal FreeShippingFrom { get; set; } = 500m;
}
```

**Singleton** är ett mönster som garanterar *exakt en* instans och ger alla tillgång till den via en global ingång (`GlobalSettings.Instance`). Och användningen är frestande enkel:

```csharp
public sealed class SingletonFreeShippingRule
{
    public bool IsFree(decimal subtotal) => subtotal >= GlobalSettings.Instance.FreeShippingFrom;
}
```

Inget att skicka in, inget att konfigurera. Det är precis det som är problemet.

### Fällan, live

Vi skriver två tester i två olika testklasser. Det första sänker gränsen för fri frakt till 100 kr:

```csharp
public class SingletonTrapDemoA
{
    [Fact]
    public void LowerTheFreeShippingLimit_ThenCheck()
    {
        GlobalSettings.Instance.FreeShippingFrom = 100m;
        Thread.Sleep(50);   // i verkligheten: något annat som tar tid

        Assert.True(new SingletonFreeShippingRule().IsFree(300m));

        GlobalSettings.Instance.FreeShippingFrom = 500m;
    }
}
```

Det andra testar att en order på 300 kr *inte* får fri frakt:

```csharp
public class SingletonTrapDemoB
{
    [Fact]
    public void OrderOf300Kronor_DoesNotGetFreeShipping()
    {
        Assert.False(new SingletonFreeShippingRule().IsFree(300m));
    }
}
```

Båda testerna är rätt skrivna. Kör dem ensamma: gröna. Kör dem tillsammans, upprepade gånger. När vi prövade, sex körningar i rad, blev det fyra röda och två gröna. xUnit kör olika testklasser **samtidigt**, och de delar `GlobalSettings.Instance`. B råkar ibland köras medan A har sänkt gränsen. Ingen har ändrat koden mellan körningarna.

Ett test som ibland är grönt och ibland rött utan att koden ändrats kallas **flaky** (skört). De är ett av de värsta som kan hända en testsvit: man slutar lita på rött, och till slut klickar man bara "kör igen".

(I exempelprojektet är de två demo-testerna avstängda med `Skip` så att sviten är grön. Ta bort `Skip` i båda för att se det själv.)

### Varför är det ett problem, egentligen?

1. **Dolt beroende.** Konstruktorn säger inte att regeln behöver inställningar. Man måste läsa hela klassen för att veta.
2. **Global föränderlig state.** Vem som helst kan ändra den, när som helst. Ingen vet vem som ändrade sist.
3. **Går inte att byta i test.** Du kan inte ge testet en egen kopia. Du delar med alla.
4. **Bryter DIP.** Klassen beror på en konkret global klass i stället för en abstraktion den fått utifrån.

### Och i Blazor: så här blir det på riktigt

Det här är inte bara ett testproblem. I **Blazor Server** körs alla besökare i *samma* serverprocess. En statisk instans delas därför mellan **alla kunder samtidigt**.

Föreställ dig att någon, för att slippa skicka runt kundvagnen, skriver `Cart.Current`, en statisk kundvagn. Då delar alla besökare på webbplatsen **samma** kundvagn. Du lägger en piratanka i vagnen och en främling ser den, och betalar för den. Det är ett riktigt fel, och det har hänt i riktiga projekt.

Så det här är en nyttig fråga att ställa om all `static` som innehåller data som ändras: *vem delar den här?*

### Lösningen: injicera inställningarna

Gör inställningarna till ett vanligt, oföränderligt objekt, och ta in det i konstruktorn:

```csharp
public sealed record ShopSettings(decimal FreeShippingFrom);

public sealed class FreeShippingRule(ShopSettings settings)
{
    public bool IsFree(decimal subtotal) => subtotal >= settings.FreeShippingFrom;
}
```

Varje test skapar sitt eget:

```csharp
[Fact]
public void IsFree_LowerThreshold_IsJustAnotherArgument()
{
    var rule = new FreeShippingRule(new ShopSettings(FreeShippingFrom: 100m));

    Assert.True(rule.IsFree(300m));
}
```

Ett annat test kan ha gränsen 500 samtidigt, utan att de märker varandra.

### Men det finns väl `AddSingleton`?

Ja, och det är samma ord för två olika saker, vilket är förvirrande:

| | Singleton-**mönstret** | `AddSingleton` (DI) |
|---|---|---|
| Vad är det? | Klassen *själv* ser till att den bara finns en gång, och alla når den globalt. | En **livstid** i containern: containern skapar en instans och ger samma till alla som ber om den. |
| Hur når man den? | `GlobalSettings.Instance`, överallt | Via konstruktorn |
| Kan man byta i test? | Nej | Ja, bygg en egen container (eller skicka in en egen instans) |
| Delas mellan tester? | Ja, genom att vara static | Nej, varje test bygger sin egen |

```csharp
[Fact]
public void Container_AddSingleton_GivesTheSameInstanceEveryTime()
{
    var services = new ServiceCollection();
    services.AddSingleton(new ShopSettings(500m));
    services.AddSingleton<FreeShippingRule>();
    using ServiceProvider provider = services.BuildServiceProvider();

    var first = provider.GetRequiredService<FreeShippingRule>();
    var second = provider.GetRequiredService<FreeShippingRule>();

    Assert.Same(first, second);
}
```

Instansen är fortfarande bara en, men det är **containern** som bestämmer det, inte klassen. Och nästa test bygger sin egen container. Du får det du ville ha (en delad instans i produktion) utan fällan (ingen kan byta den i test).

Det gäller dock att komma ihåg det du lärde dig om livstider i förra veckan: en singleton som håller i något scoped, som en kundvagn per användare, är en **captive dependency**. Delad state hör inte hemma i en singleton.

### När är en klassisk Singleton okej?

Nästan aldrig i din egen kod. Det finns ett undantag som är rimligt: ett objekt som är **oföränderligt och utan beroenden**, till exempel `StringComparer.Ordinal` eller `Array.Empty<T>()`. Där finns inget att dela fel, och inget att byta i testet. Ändras objektet, eller pratar det med omvärlden (fil, nät, klocka), ska det injiceras.

## Proffsens tips

När jag ser `.Instance` i en kodgranskning ställer jag en enda fråga: *kan jag byta ut den här i ett test?* Är svaret nej, vill jag veta varför. Oftast finns det inget bra skäl, det var bara snabbast just då. Det är som en gemensam tandborste i familjen: det fungerar, tills någon blir sjuk.

Och om du ska välja ett enda mönster att lära dig ordentligt den här veckan, välj fabriken. Den löser ett problem du har varje dag: att veta *hur* något ska skapas, på ett enda ställe.

## Sammanfattning

- **Factory:** samla kunskapen om hur något skapas på ett ställe. Vänta tills `new` verkligen sprids.
- **Singleton-mönstret:** en global instans. Dolt beroende, delad föränderlig state, går inte att byta i test. Ger flaky tester, och i Blazor Server delas den av alla besökare.
- **`AddSingleton`:** inte samma sak. En *livstid*, styrd av containern, injicerad i konstruktorn.
- **Lösningen:** injicera oföränderliga inställningar. Varje test skapar sina egna.
- **Namnet kommer efteråt:** känn igen problemet först.

Övningarna står i [15_factory_singleton_ovningar.md](../exercises/15_factory_singleton_ovningar.md).

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
