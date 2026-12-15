# TDD i par: testlista, fake it och buggar först

I fredagsläxan körde ni red, green, refactor på egen hand: en regel i taget, ett villkor i taget. Det kan ni redan. Idag tar vi det **tillsammans**, i par, och lägger till tre verktyg som gör rytmen snabbare: **testlistan**, **fake it** och **buggen först**.

Vi fortsätter i gummiankshopen. Dagens uppgift: portot.

## Kunden beställer

> *"Under 500 gram kostar frakten 39 kronor. Upp till 2 kilo 69 kronor. Tyngre än så 129. Och köper man för 500 kronor eller mer är det fri frakt."*

Hade ni skrivit koden direkt hade det blivit ett gäng `if`. Vi gör det med TDD, men först en sak.

## Verktyg 1: testlistan

Innan du skriver ett enda test: skriv en **lista** med vad som ska fungera. På papper eller i en kommentar. Inga detaljer, bara scenarier:

- 100 g, litet köp: 39
- 501 g: 69
- 2 001 g: 129
- köp på 500 kr: 0
- noll gram: kastar

Listan gör tre saker: du ser hela uppgiften, du kan välja *nästa* test (inte det som lockar mest), och du kan lägga till när du kommer på nya fall under vägen. Du behöver inte skriva alla tester på en gång. Ett i taget, från listan.

## Verktyg 2: fake it, och en Taylor Swift-regel

Du har redan sett *fake it* (skriv det enklaste som gör testet grönt, även om det är fusk). Här är det i portot.

🔴 Första testet från listan:

```csharp
[Fact]
public void Calculate_LightParcel_Costs39()
{
    decimal cost = new ShippingCalculator().Calculate(weightGrams: 100, subtotal: 100m);

    Assert.Equal(39m, cost);
}
```

🟢 Det enklaste som kan fungera:

```csharp
public decimal Calculate(int weightGrams, decimal subtotal) => 39m;
```

Fusk? Ja. Men som Taylor Swift sa: *"They said, 'Babe, you gotta fake it 'til you make it,' and I did."* Vi låtsas tills ett test tvingar oss att *bli* det.

🔴 Nästa test: 501 gram ska kosta 69. Nu räcker inte `39m`. **Det är triangulering**: ett test till tills fusket inte håller, och bara *då* skriver du den riktiga koden.

🟢

```csharp
public decimal Calculate(int weightGrams, decimal subtotal) =>
    weightGrams <= 500 ? 39m : 69m;
```

Och så vidare ner i listan. Varje test tvingar fram en liten bit till.

```csharp
public decimal Calculate(int weightGrams, decimal subtotal)
{
    if (weightGrams < 1)
    {
        throw new ArgumentOutOfRangeException(nameof(weightGrams), weightGrams, "Vikten måste vara minst 1 gram.");
    }

    if (subtotal >= FreeShippingFrom)
    {
        return 0m;
    }

    return weightGrams switch
    {
        <= 500 => 39m,
        <= 2000 => 69m,
        _ => 129m
    };
}
```

Hela slutresultatet, med alla tester, finns i [`duckshop_tdd`](../examples/duckshop_tdd/).

Observera ordningen: *gränsfallen* (500 och 501, 2 000 och 2 001) kom ur testlistan, inte ur koden. Det är därför TDD ger bra gränstester nästan gratis.

## Verktyg 3: buggen först

Det här är den bästa användningen av TDD i verkligheten. En kund hör av sig:

> *"Jag hade kupongen JULANKA10 som gäller till 31 december. Jag handlade den 31:a och fick ingen rabatt!"*

Frestelsen är att öppna koden och leta. Gör inte det. **Skriv först ett test som återskapar buggen.**

```csharp
[Fact]
public void Calculate_OnTheLastDay_StillGivesTheDiscount()
{
    var coupon = new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31));

    decimal discount = new DiscountCalculator().Calculate(coupon, 400m, new DateOnly(2026, 12, 31));

    Assert.Equal(40m, discount);
}
```

🔴 Rött: buggen är bekräftad, och vi vet att testet fångar den. 🟢 Fixa. Nu kan buggen aldrig komma tillbaka utan att någon märker det.

Ordningen är viktig. Hade du fixat först och skrivit testet sen hade du aldrig sett testet rött, och då vet du inte om det hade upptäckt buggen.

## Ping-pong i par

I par använder ni **ping-pong**:

1. A skriver ett test (rött).
2. B skriver koden (grönt).
3. Byt. B skriver nästa test, A skriver koden.
4. Båda städar tillsammans.

Fördelen: ingen kan hoppa över "rött", och båda är hela tiden med. Ni märker fort om ni tänker olika, vilket är det som gör det värt att göra.

## Kata: rabattkupongen

Er egen uppgift i övningarna: bygg `DiscountCalculator` med ping-pong och en testlista. Reglerna:

- Procent av varorna, avrundat till hela kronor (halvor uppåt).
- Minsta köp.
- Sista giltiga dagen gäller fortfarande.

Skriv testlistan först, tillsammans.

## När TDD inte lönar sig

| Läge | Varför |
|---|---|
| Du utforskar och vet inte hur lösningen ser ut | Gränssnittet ändras tre gånger. Skissa först |
| Rent visuellt, till exempel Blazor-sidans layout | Svårt att uttrycka som test |
| Engångsskript | Testet kostar mer än skriptet |
| Mest anrop till tredjepartsbibliotek | Du testar biblioteket |

## Testerna är specifikationen

En bieffekt som är lätt att missa: när testlistan är klar *är den specifikationen*. Ge `ShippingCalculatorTests.cs` till någon, människa eller AI, utan koden, och be om en implementation. Är testerna bra blir koden rätt. Är testerna dåliga blir koden fel, men fel på ett sätt som visar vad som saknas. Det är en av anledningarna till att vi i vecka 52 tittar på hur man promptar AI för testbar kod.

## Proffsens tips

Det farligaste steget är mellan rött och grönt, för där vill alla hoppa direkt till den "riktiga" lösningen. Gör inte det. När jag ser en kollega skriva femtio rader för att få ett test grönt vet jag att testet var för stort. Dela det. Det är som att baka: ett lager i taget, inte hela tårtan i ugnen på en gång.

## Sammanfattning

- **Testlista** först: se hela uppgiften, välj nästa test.
- **Fake it** och **triangulering**: fusket får leva tills ett test tvingar bort det.
- **Buggen först**: skriv testet som återskapar buggen innan du fixar.
- **Ping-pong** i par: en testar, en kodar, byt.
- TDD passar inte alltid. Utforskande kod och engångsskript är exempel.

Övningarna står i [13_tdd_ovningar.md](../exercises/13_tdd_ovningar.md).

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
