# Övningar lektion 4: SRP, vem ringer?

Ni har redan lagt till barnrabatten live. Nu använder ni koden ni har för att tänka på ansvar. Utgå från er egen version av Fjällstugan. Hänvisningarna nedan (`PriceCalculator`, `BookingService` m.fl.) finns också i `fjallstugan_claude` i vecka 1.

Gör i ordning. Alla övningar tar högst 15 minuter. Börja på 🟢.

## 🟢 1. Vem ringer?

Fyll i tabellen för fem klasser i er kod. Kolumn tre är det viktiga: skriv en riktig roll, inte "kunden".

| Klass | Vad den gör | Vem ringer om den måste ändras? |
|---|---|---|
| `ChristmasSurcharge` | | |
| `StandardRoomRates` | | |
| `BookingService` | | |
| `ConsoleBookingNotifier` | | |
| `PriceCalculator` | | |

Vilken rad är svårast att fylla i? Det är oftast där ansvaret är otydligt.

<details>
<summary>Lösningsförslag</summary>

| Klass | Vem ringer? |
|---|---|
| `ChristmasSurcharge` | Ekonomi eller marknad: "julen ska kosta 50 % mer, inte 40 %" |
| `StandardRoomRates` | Ekonomi: ny prislista |
| `BookingService` | Den som äger bokningsflödet: "vi ska också skicka en sak till städ" |
| `ConsoleBookingNotifier` | Reception eller IT: hur bekräftelsen visas |
| `PriceCalculator` | Ekonomi, men också IT: hur reglerna kombineras och i vilken ordning |

`PriceCalculator` är svårast. Den har en aktör (ekonomi), men den har två slags ändringsskäl: *vilka* regler som finns och *hur* de räknas ihop. Det räcker inte för ett SRP-brott, men det är värt att ha koll på.

</details>

## 🟢 2. Fem önskemål

Chefen kommer med fem ändringar. För varje: vilken klass (eller vilka klasser) måste ni ändra, och hur många?

1. Vi ska ta betalt 600 kr per natt för rumstyp 2.
2. Bekräftelsen ska skickas som SMS i stället för att skrivas i konsolen.
3. Nytt tillägg: 20 % extra under påsk.
4. Bokningar ska sparas i en databas i stället för i minnet.
5. Rabatterna ska visas i kvittot i en annan ordning.

<details>
<summary>Lösningsförslag</summary>

1. `StandardRoomRates`. En klass.
2. Ny klass som implementerar `IBookingNotifier`, och en rad där den kopplas in. `BookingService` ändras inte.
3. Ny klass som implementerar `INightSurcharge`, och en rad i `CreateDefault`. Se lektion 5.
4. Ny klass som implementerar `IBookingRepository`. `BookingService` ändras inte.
5. Beror på vad "visas" betyder. Gäller det *beräkningsordningen* ändras `CreateDefault` (och priset kan ändras!). Gäller det bara *utskriften* ändras notifieraren. Samma mening, två olika aktörer. Det är skälet till att man frågar vem som ringer.

Om en ändring tvingar er att öppna många filer är det ett tecken. Om den bara tvingar er att öppna *rätt* fil är SRP på plats.

</details>

## 🟡 3. En klass som gör för mycket

Titta på metoden `Calculate` i `PriceCalculator`. Den gör fyra saker: räknar grundpris, summerar tillägg, tillämpar rabatter och ser till att priset aldrig blir negativt.

- Vilka av de fyra har *olika* aktörer? Vilka har samma?
- Regeln "ett pris kan aldrig bli negativt": vem äger den egentligen, ekonomi eller IT? Spelar det någon roll var den ligger?

Argumentera för både att dela upp och att låta det vara. Välj sedan en sida.

<details>
<summary>Lösningsförslag</summary>

Grundpris, tillägg och rabatter ändras av ekonomi. De delas redan upp: tilläggen och rabatterna är egna klasser.

"Aldrig negativt" är en affärsregel ("vi betalar aldrig ut pengar till gästen"). Den är ekonomins, men den ligger som en `Math.Max` i slutet av `Calculate`, där ingen letar. Vem som äger den har betydelse: om ekonomi vill ändra den (till exempel att priset aldrig går under 100 kr) måste någon veta att den ligger där.

Båda svaren går att försvara. Dela upp om regeln ska testas för sig eller ändras ofta. Låt den vara om `Calculate` är liten och regeln står tydligt. Fjällstugan har fyra rader. Poängen är att ni valde med ett skäl.

</details>

## 🔴 4. SRP i er egen LIA-kod

Hitta en klass i kod ni skrivit eller läst på LIA som ändras av *två olika aktörer*. Beskriv klassen och aktörerna för en kompis utan att visa koden. Kan kompisen gissa var klassen ska delas?

<details>
<summary>Lösningsförslag</summary>

Typiska exempel: en `Order`-klass som både räknar moms (ekonomi) och formaterar PDF-kvittot (design), eller en `User`-klass med både inloggningslogik (säkerhet) och visning av profilen (produkt).

Delningen är rätt när gissningen blir rätt. Är kompisen osäker är det oftast ett tecken på att ansvaret fortfarande är otydligt, inte att koden är bra.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
