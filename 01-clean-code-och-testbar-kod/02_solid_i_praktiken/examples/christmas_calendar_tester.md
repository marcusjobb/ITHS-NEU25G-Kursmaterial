# Unit tests med xUnit: `[Fact]`, `[Theory]`, AAA och exceptions

Vi testar en liten klass, `ChristmasCalendar`, som räknar dagar till julafton och översätter ett månadsnummer till ett månadsnamn.
Klassen är liten med flit: all uppmärksamhet ska ligga på **hur testerna är byggda**.

Tre saker går vi igenom:

1. `[Fact]` och `[Theory]` med `[InlineData]`: ett test eller många testfall.
2. **AAA**: Arrange, Act, Assert. Så får varje test samma form.
3. Att testa att koden **kastar ett exception** när den ska det.

## Koden vi testar

Det här är klassen som testerna ska pröva. Den kallas **SUT**, *system under test*.

```cs
namespace Countdown_till_Xmas_Eve_Live;

using System;
using System.Collections.Generic;
using System.Text;
public class ChristmasCalendar
{
    public int DaysUntilChristmasEve(DateOnly today)
    {
        var christmas = new DateOnly(today.Year, 12, 24);
        var days = christmas.DayNumber - today.DayNumber;
        if (days < 0)
        {
            christmas = new DateOnly(today.Year + 1, 12, 24);
            days = christmas.DayNumber - today.DayNumber;
        }
        return days;
    }

    public string? WhatMonth(int month)
    {
        switch (month)
        {
            case 1: return "January";
            case 2: return "February";
            case 3: return "March";
            case 4: return "April";
            case 5: return "May";
            case 6: return "June";
            case 7: return "July";
            case 8: return "August";
            case 9: return "September";
            case 10: return "October";
            case 11: return "November";
            case 12: return "December";
            default:
                {
                    var up = new ArgumentOutOfRangeException("Det finns ingen sådan månad pucko!");
                    throw up;
                }
        }
    }

}
```

Lägg märke till två saker:

- `DaysUntilChristmasEve` tar dagens datum **som parameter**. Den frågar aldrig klockan själv (`DateOnly.FromDateTime(DateTime.Now)`).
  Det är därför vi kan testa den: vi bestämmer själva vilken dag det är. Kod som hämtar tiden inifrån går inte att testa på samma sätt.
- `WhatMonth` kastar `ArgumentOutOfRangeException` när numret inte är en månad. Det är beteendet vi vill bevisa med ett test.

## Testklassen

```cs
namespace ChristmasCalendar_Tests;

using Countdown_till_Xmas_Eve_Live;

public class UnitTest1
{
```

Några saker att se:

- `using Countdown_till_Xmas_Eve_Live;` ger oss tillgång till `ChristmasCalendar` i det andra projektet.
- Det står ingen `using Xunit;` här. Den ligger i projektfilen som `<Using Include="Xunit" />`, och därför gäller den i alla filer i testprojektet.
- Klassen har inget attribut. xUnit letar efter **metoder** med `[Fact]` eller `[Theory]`, inte efter klasser med ett särskilt märke.

## `[Fact]` eller `[Theory]`?

| | `[Fact]` | `[Theory]` |
|---|---|---|
| Vad det är | Ett test som alltid gäller | Ett test som gäller för **flera värden** |
| Parametrar | Inga | Ja, fylls från `[InlineData]` |
| Antal körningar | En | En per `[InlineData]` |
| Använd när | Ett enda scenario räcker | Samma logik ska bevisas med flera indata |

Testerna i den slutliga koden är alla `[Theory]`. Men i lektionen började det som ett `[Fact]`, och det är värt att se hur det blev en `[Theory]`.

## Steg 1: ett `[Fact]`

Det första testet gällde en enda dag, julafton 2026, och började som ett `[Fact]`:

> **Rekonstruerad, inte originalet.** Så här såg det ut i princip, med samma AAA-kropp som i den slutliga koden.
> Metodnamnet och variablerna är gissade. Själva koden från lektionen är det som står under rubriken "Theory och InlineData".

```cs
[Fact]
public void Count_days_till_Xmas_Eve()
{
    // Arrange
    var today = new DateOnly(2026, 12, 24);
    var _sut = new ChristmasCalendar();

    // Act
    var days = _sut.DaysUntilChristmasEve(today);

    // Assert
    Assert.Equal(0, days);
}
```

Datumet och det förväntade svaret är **hårdkodade** i metoden. Det går bra så länge vi bara testar en dag.

## Steg 2: problemet

Sedan ville vi pröva fler dagar: 23 dec, 25 dec, skottåret och en dag mitt i året. Med `[Fact]` hade det blivit en nästan likadan metod per datum, där bara siffrorna skiljer.
Det är då `[Theory]` kommer in: **lyft ut det som skiljer** (datum och väntat svar) till `[InlineData]`, och behåll metoden.

## Theory och InlineData: ett test, fem testfall

```cs
    [Theory]
    [InlineData(2026, 12, 24, 0)]
    [InlineData(2026, 12, 23, 1)]
    [InlineData(2026, 12, 25, 364)]
    [InlineData(2027, 12, 25, 365)]
    [InlineData(2026, 1, 1, 357)]
    public void Count_days_till_Xmas_Eve(int year, int month, int day, int daysleft)
```

Så här läser du det:

- `[Theory]` säger att metoden **tar emot data** och körs en gång per rad.
- Varje `[InlineData(...)]` är ett testfall. Värdena går till metodens parametrar **i samma ordning**:
  `2026, 12, 24, 0` blir `year = 2026`, `month = 12`, `day = 24`, `daysleft = 0`.
- I testlistan i Visual Studio eller Rider syns fem separata testfall. Går ett fall sönder pekar listan ut exakt vilket.

Varför just de här fem? De är inte slumpade, de ligger vid **gränserna**:

| Datum | Väntat | Varför det är med |
|---|---|---|
| 24 dec 2026 | 0 | Själva julafton 🎅 |
| 23 dec 2026 | 1 | Dagen före 🎄🎁 |
| 25 dec 2026 | 364 | Dagen efter: nu räknar vi till **nästa** års julafton 🥲 |
| 25 dec 2027 | 365 | Nästa julafton ligger i ett skottår (2028) 😮, så året har en dag extra |
| 1 jan 2026 | 357 | Långt ifrån jul 😭, mitt i den vanliga grenen |

## Skottårsfällan: varför två fall efter jul?

Från början löste vi "julen har redan passerat" på det enklaste sättet: när antalet dagar blev negativt la vi bara till `365`. Det ser rimligt ut, och det går att locka fram felet med ett test:

- **25 dec 2026** ger `-1 + 365 = 364`. Det stämmer, eftersom 2027 inte är ett skottår. Testet är **grönt**.
- **25 dec 2027** ger också `-1 + 365 = 364`. Men rätt svar är **365**, eftersom nästa julafton ligger i 2028, som är ett skottår med en extra dag (29 feb). Testet blir **rött**.

Det är därför båda fallen finns med: det första visar att idén *verkar* fungera, och det andra avslöjar felet. Utan 2027-fallet hade `+ 365` klarat alla tester och buggen hade legat kvar, eftersom ett test som bara prövar en gynnsam dag ger falsk trygghet.

Lösningen i den slutliga klassen är att bygga **nästa års julafton som ett riktigt datum** (`new DateOnly(today.Year + 1, 12, 24)`) och låta `DayNumber` räkna. Då hanterar kalendern skottåret åt oss och vi behöver inte gissa antalet dagar.

## AAA: Arrange, Act, Assert

Här är testmetodens kropp:

```cs
    {
        // Arrange
        var today = new DateOnly(year, month, day);
        var _sut = new ChristmasCalendar(); 
            // SUT = System under test

        // Act
        var days = _sut.DaysUntilChristmasEve(today);

        // Assert
        Assert.Equal(daysleft, days);
    }
```

Alla bra tester har samma tre delar, i den ordningen:

- **Arrange** (ställ upp): skapa det testet behöver. Här datumet `today` och `ChristmasCalendar`. Variabeln heter `_sut` som en påminnelse om att det är objektet vi testar.
- **Act** (agera): gör **en** sak, det som testas. Här ett enda anrop till `DaysUntilChristmasEve`.
- **Assert** (kontrollera): jämför resultatet med det förväntade. `Assert.Equal(expected, actual)` tar det väntade värdet **först**.

Kommentarerna `// Arrange`, `// Act` och `// Assert` är vanliga i undervisning och i team som vill ha samma form överallt.
När du har lärt dig mönstret räcker det ofta med en tom rad mellan delarna, och det ser du i de två testerna längre ned.

Kommentaren `// SUT = System under test` förklarar förkortningen för den som ser den första gången.

## Samma mönster, med text

```cs
    [Theory]
    [InlineData(1, "January")]
    [InlineData(2, "February")]
    [InlineData(3, "March")]
    [InlineData(4, "April")]
    [InlineData(5, "May")]
    [InlineData(6, "June")]
    [InlineData(7, "July")]
    [InlineData(8, "August")]
    [InlineData(9, "September")]
    [InlineData(10, "October")]
    [InlineData(11, "November")]
    [InlineData(12, "December")]
    public void CheckMonth(int input, string expected)
    {
        var cal = new ChristmasCalendar();
    
        var actual = cal.WhatMonth(input);

        Assert.Equal(expected, actual);
    }
```

Samma form, andra datatyper: en `int` in och en `string` ut.

- Tolv `[InlineData]` ger tolv testfall, ett per månad. Det vore tröttsamt att skriva som tolv `[Fact]`.
- Här står inga AAA-kommentarer, men delarna finns kvar. Arrange är raden med `new ChristmasCalendar()`, Act är `cal.WhatMonth(input)` och Assert är `Assert.Equal(expected, actual)`. De skiljs åt av tomma rader.
- Namnen `input`, `expected` och `actual` gör att testet läses utan förklaring.

## Att fånga ett exception

```cs
    [Theory]
    [InlineData(16)]
    [InlineData(13)]
    [InlineData(-3)]
    public void CheckMonthInvalid(int input)
    {
        var cal = new ChristmasCalendar();

        Assert.Throws<ArgumentOutOfRangeException>
            (
                () => cal.WhatMonth(input)
            );
    }
```

Det här är **felvägen**: vad ska hända när någon ger oss fel indata?

- `Assert.Throws<ArgumentOutOfRangeException>(...)` säger att anropet **ska kasta just den typen**. Kastas ingenting, eller en annan typ, misslyckas testet.
- Anropet står i en **lambda**, `() => cal.WhatMonth(input)`. Det måste göra det: koden ska köras *inuti* `Assert.Throws`, som kan fånga exceptionet. Anropar du `WhatMonth` före `Assert.Throws` kraschar testet av exceptionet i stället för att bevisa det.
- Här slås Act och Assert ihop. Det går inte att dela upp, eftersom anropet och kontrollen sker i samma uttryck.
- `Assert.Throws<T>` kräver **exakt** typen. Vill du även godta subklasser används `Assert.ThrowsAny<T>`.
- `[Theory]` fungerar lika bra här. Tre värden, tre testfall: `16`, `13` och `-3`.

## Att diskutera

1. De giltiga månaderna är 1 till 12. Fallen `13`, `16` och `-3` ligger utanför. **Vilket värde saknas** vid den andra gränsen?
2. Vi sa att `DaysUntilChristmasEve` tar `today` som parameter för att kunna testas. Hur hade testet sett ut om metoden hämtat dagens datum själv?
3. Testmetoderna heter `Count_days_till_Xmas_Eve`, `CheckMonth` och `CheckMonthInvalid`. Följer namnen samma stil? Vad skulle ett namn som berättar **vad som förväntas** kunna heta?
4. Variabeln heter `_sut` men är en lokal variabel. Vad brukar ett inledande understreck markera i C#?

## Hela koden

Klassen som testas:

```cs
namespace Countdown_till_Xmas_Eve_Live;

using System;
using System.Collections.Generic;
using System.Text;
public class ChristmasCalendar
{
    public int DaysUntilChristmasEve(DateOnly today)
    {
        var christmas = new DateOnly(today.Year, 12, 24);
        var days = christmas.DayNumber - today.DayNumber;
        if (days < 0)
        {
            christmas = new DateOnly(today.Year + 1, 12, 24);
            days = christmas.DayNumber - today.DayNumber;
        }
        return days;
    }

    public string? WhatMonth(int month)
    {
        switch (month)
        {
            case 1: return "January";
            case 2: return "February";
            case 3: return "March";
            case 4: return "April";
            case 5: return "May";
            case 6: return "June";
            case 7: return "July";
            case 8: return "August";
            case 9: return "September";
            case 10: return "October";
            case 11: return "November";
            case 12: return "December";
            default:
                {
                    var up = new ArgumentOutOfRangeException("Det finns ingen sådan månad pucko!");
                    throw up;
                }
        }
    }

}
```

Testerna:

```cs
namespace ChristmasCalendar_Tests;

using Countdown_till_Xmas_Eve_Live;

public class UnitTest1
{
    [Theory]
    [InlineData(2026, 12, 24, 0)]
    [InlineData(2026, 12, 23, 1)]
    [InlineData(2026, 12, 25, 364)]
    [InlineData(2027, 12, 25, 365)]
    [InlineData(2026, 1, 1, 357)]
    public void Count_days_till_Xmas_Eve(int year, int month, int day, int daysleft)
    {
        // Arrange
        var today = new DateOnly(year, month, day);
        var _sut = new ChristmasCalendar(); 
            // SUT = System under test

        // Act
        var days = _sut.DaysUntilChristmasEve(today);

        // Assert
        Assert.Equal(daysleft, days);
    }
    [Theory]
    [InlineData(1, "January")]
    [InlineData(2, "February")]
    [InlineData(3, "March")]
    [InlineData(4, "April")]
    [InlineData(5, "May")]
    [InlineData(6, "June")]
    [InlineData(7, "July")]
    [InlineData(8, "August")]
    [InlineData(9, "September")]
    [InlineData(10, "October")]
    [InlineData(11, "November")]
    [InlineData(12, "December")]
    public void CheckMonth(int input, string expected)
    {
        var cal = new ChristmasCalendar();
    
        var actual = cal.WhatMonth(input);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(16)]
    [InlineData(13)]
    [InlineData(-3)]
    public void CheckMonthInvalid(int input)
    {
        var cal = new ChristmasCalendar();

        Assert.Throws<ArgumentOutOfRangeException>
            (
                () => cal.WhatMonth(input)
            );
    }
}
```
