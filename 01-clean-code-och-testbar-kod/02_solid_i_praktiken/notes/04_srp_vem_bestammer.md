# Lektion 4: SRP, eller vem bestämmer över koden?

Förra veckan låste vi Pelles beteende med tester och bröt ut prisberäkningen. Nu ska barnrabatten in på riktigt. Men innan vi skriver en rad kod: *var* ska den ligga? Det är där SOLID börjar.

SOLID är fem principer som Robert C. Martin samlade i början av 2000-talet (namnet SOLID myntades av Michael Feathers). Ni har säkert hört dem förut, och kanske rabblat dem på en intervju. Den här veckan handlar inte om att kunna dem utantill. Den handlar om att veta **vilket problem** varje princip löser, och när den gör mer skada än nytta.

| Bokstav | Princip | Kort |
|---|---|---|
| S | Single Responsibility Principle | En modul ansvarar inför en aktör |
| O | Open/Closed Principle | Öppen för utökning, stängd för ändring |
| L | Liskov Substitution Principle | En subtyp ska gå att använda där bastypen förväntas |
| I | Interface Segregation Principle | Ingen ska tvingas bero på metoder den inte använder |
| D | Dependency Inversion Principle | Bero på abstraktioner, inte på konkreta klasser |

## "En sak" är fel definition

Den vanligaste förklaringen av SRP är "en klass ska göra en sak". Den är nästan oanvändbar. Vad är *en sak*? Att boka en stuga är en sak. Att räkna ut ett pris är också en sak. Att multiplicera med 1,25 är också en sak.

Martin har själv formulerat om principen flera gånger. Den skarpaste versionen står i *Clean Architecture* (2017):

> "A module should be responsible to one, and only one, actor."

En **aktör** är en person eller grupp som kan kräva att koden ändras. Frågan är alltså inte "hur många saker gör klassen?", utan **"vem ringer när den här koden måste ändras?"**

## Vem ringer om Pelles kod?

Gå tillbaka till Pelles `Boka`. Vilka i Fjällstugans organisation kan tänkas vilja ändra den?

| Del av `Boka` | Vem ringer? | Exempel på ändring |
|---|---|---|
| Nattpris, helgtillägg, rabatter | **Ekonomi** | "Barnrabatt från 1 januari" |
| `Console.WriteLine("Bokat: ...")` | **Receptionen** | "Kvittot ska visa vad gästen sparade" |
| `bokningar.Add(...)` som sträng | **IT/drift** | "Vi flyttar till en databas" |

Tre aktörer i en metod. Det betyder tre anledningar att ändra den, och tre sätt att råka förstöra någon annans del. När ekonomi vill ha barnrabatt måste någon öppna samma metod som sparar bokningarna. Det är så man en fredag eftermiddag lyckas ändra datumformatet i bokningslistan när man egentligen skulle ändra ett pris.

## Uppdelningen

I förra veckan bröt vi redan ut `PriceCalculator`. Den svarar inför ekonomi. Det som är kvar i `Boka` är utskriften (receptionen) och lagringen (IT). Vi gör dem till var sin typ. Först ett par små typer för det som en bokning består av, i var sin fil:

```csharp
public record BookingRequest(RoomType RoomType, DateTime CheckIn, int Nights, bool IsRegularCustomer, int Children = 0);
```

```csharp
public record Booking(string GuestName, BookingRequest Request, decimal Price);
```

`BookingRequest` samlar det som Pelle skickade som fem lösa parametrar (`n`, `d`, `a`, `t`, `f`). Barnen får en egen parameter med standardvärdet 0, så att alla befintliga anrop fungerar som förut.

Hur lagringen och utskriften ser ut tar vi på torsdag, när vi pratar om DIP. Idag räcker det att se att de **inte** ska ligga i samma klass som priset.

## Barnrabatten: första försöket

Ekonomi har bestämt: **100 kr rabatt per barn och natt**. Det enklaste är att lägga till en rad i `PriceCalculator`:

```csharp
if (request.Nights >= 7) total *= 0.9m;          // veckorabatt
if (request.IsRegularCustomer) total -= 150m;     // stammisrabatt
total -= request.Children * request.Nights * 100m; // barnrabatt
```

Det fungerar. Testerna från förra veckan är gröna, eftersom `Children` är 0 i alla gamla anrop. Är vi klara?

Titta på listan och tänk ett halvår framåt. Julkampanj. Sportlovsrabatt. Företagsavtal. Varje ny regel är en ny rad mitt i samma metod, och varje gång måste någon tänka på **ordningen**, som ni vet sedan förra veckan är affärslogik. Metoden ansvarar fortfarande bara inför ekonomi, så SRP är uppfyllt. Men den blir allt farligare att ändra. Det problemet löser nästa princip, på eftermiddagen.

## SRP kan överdrivas

Det finns en klassisk fälla: att dela upp *allt*. `PriceForNightCalculator`, `WeekendSurchargeApplier`, `WeeklyDiscountChecker` … tolv klasser med en metod var, och för att förstå priset måste man öppna alla tolv.

Testa uppdelningen med aktörsfrågan. Om helgtillägget och nattpriset alltid ändras av samma person, av samma anledning, vid samma tillfälle, hör de ihop. Att dela dem gör inte koden mer SOLID. Det gör den bara längre.

> Dela när två aktörer ändrar samma kod. Dela inte bara för att du kan.

## Övning: vem ringer?

🟢 Ta en klass du minns från LIA, eller från ett eget projekt. Lista dess publika metoder. Skriv för varje metod vem som skulle ringa om den behövde ändras. Hur många aktörer hittar du?

🟡 Titta på `PriceCalculator` efter barnrabatten. Finns det något i den som en *annan* aktör än ekonomi kan vilja ändra? (Tips: vem bestämmer vilka dagar som är helg?)

🔴 Hitta ett exempel där två metoder i samma klass ändras av *samma* aktör men av *olika* anledningar. Är det ett SRP-brott?

<details>
<summary>Lösningsförslag</summary>

🟡 Helgtillägget gäller fredag och lördag. Vem bestämmer det? Troligen ekonomi, men det kan också vara en *affärsregel* som marknad eller ledning äger ("söndag räknas som helg under sportlovet"). Om det är så hör regeln hemma bland prisreglerna, inte i grundpriset. Det finns inget givet svar, och det är poängen: SRP handlar om organisationen kring koden, och den känner du bara till om du frågar.

🔴 Ett vanligt exempel är en rapportklass där ekonomi både vill ändra *uträkningen* och *formatet*. Samma aktör, olika anledningar. De flesta skulle säga att det inte är ett SRP-brott enligt aktörsdefinitionen. Men om uträkningen också används någon annanstans kan det ändå vara klokt att dela. Har du ett annat resonemang som håller är det lika rätt.

</details>

## Frågor att fundera på

- Varför är "en klass ska göra en sak" en dålig definition av SRP?
- Vilka aktörer fanns runt koden på din LIA-plats? Syntes de i hur koden var uppdelad?
- När blir en uppdelning för SRP:s skull ett problem i sig?

Fortsättning: [Lektion 5: OCP och LSP](05_ocp_och_lsp.md)

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
