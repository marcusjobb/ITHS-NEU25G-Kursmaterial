# Fjällstugan: Claudes version

Samma uppgift som i [lektion 2](../../notes/02_vad_kostar_dalig_kod.md): **lägg till barnrabatt** i Pelles bokningssystem. Här gjord med SOLID och clean code, som ett förslag att jämföra med. Det är inte det enda rätta svaret. Jämför med [Pelles original](../fjallstugan_original/) och [Marcus version från lektionen](../fjallstugan_marcus/).

```bash
dotnet build
dotnet test     # 21 tester
```

## Reglerna

| Regel | Värde | Var |
|---|---|---|
| Grundpris per natt | Standard 895, Family 1 295, Suite 2 450 | `StandardRoomRates` |
| Helgtillägg | +25 % fredag och lördag (inte söndag) | `WeekendSurcharge` |
| Jultillägg | +50 % den 24–26 december, utöver helgtillägg | `ChristmasSurcharge` |
| Veckorabatt | −10 % vid 7 nätter eller fler | `WeeklyDiscount` |
| Stammisrabatt | −150 kr per bokning | `RegularCustomerDiscount` |
| **Barnrabatt** | −200 kr per natt | `ChildDiscount` |

Rabatterna räknas i ordningen ovan. **Ordningen är affärslogik** (15 kr i lektion 3), och därför står den på ett enda ställe: `PriceCalculator.CreateDefault()`.

## Hur koden är uppdelad

```
Fjallstugan/
├── RoomType.cs, BookingRequest.cs     vad kunden vill boka (ogiltiga värden stoppas här)
├── Pricing/                           allt som har med pris att göra
│   ├── PriceCalculator.cs             räknar, inget annat
│   ├── IRoomRates  → StandardRoomRates
│   ├── INightSurcharge → WeekendSurcharge, ChristmasSurcharge
│   ├── IDiscount   → WeeklyDiscount, RegularCustomerDiscount, ChildDiscount
│   └── PriceLine, PriceBreakdown      kvittot: grundpris, tillägg, rabatter, summa
└── Bookings/                          det Pelles Boka gjorde utöver att räkna
    ├── BookingService.cs              räkna → spara → meddela
    ├── IBookingRepository → InMemoryBookingRepository
    └── IBookingNotifier   → ConsoleBookingNotifier
```

## SOLID, bokstav för bokstav

- **S, Single Responsibility.** Pelles `Boka` räknade, sparade och skrev ut. Nu räknar `PriceCalculator`, `IBookingRepository` sparar och `IBookingNotifier` meddelar. `BookingService` samordnar bara.
- **O, Open/Closed.** Barnrabatten blev en ny klass, `ChildDiscount`, och en rad i listan. Ingen befintlig regel ändrades. Ett sportlovstillägg blir på samma sätt en ny `INightSurcharge`.
- **L, Liskov.** Alla rabatter följer samma kontrakt: de returnerar ett belopp och ändrar ingenting. Därför kan `PriceCalculator` behandla dem lika, och testet kan skicka in en egen `FixedDiscount`.
- **I, Interface Segregation.** Små gränssnitt med en metod var. En rabatt behöver inte veta något om nätter eller helger.
- **D, Dependency Inversion.** `PriceCalculator` och `BookingService` får sina beroenden utifrån. Inget `static`, inget `new` på konsol eller lista inne i logiken. Det är därför allt går att testa.

## Clean code i det lilla

- Namn som säger vad: `isRegularCustomer` i stället för `bool f`, `nights` i stället för `int a`.
- Inga magiska tal. Varje värde är en namngiven konstant i den klass som äger regeln.
- `DateOnly` i stället för `DateTime`: en natt har inget klockslag.
- Konsolutskriften har fast svenskt format, så att den inte ändras med datorns språkinställningar (🔴-frågan i lektion 3).

## Medvetna ändringar mot Pelle

Pelles beteende är låst av testerna där det är rimligt. Fyra saker är ändrade med flit, och testerna visar vilka:

| Pelle | Här | Varför |
|---|---|---|
| 0 nätter + stammis = −150 kr | 0 nätter går inte att boka | En bokning utan natt är ingen bokning |
| Rumstyp 4 = gratis | Okänd rumstyp går inte att boka | Ett gratisrum är ett fel, inte ett erbjudande |
| Priset kan bli negativt | Lägst 0 kr | Vi betalar inte kunder för att bo |
| `public static List<string> bokningar` med `"namn;datum;nätter;pris"` | `IBookingRepository` med hela `Booking`-objekt | En global lista delas av alla, även testerna, och en sträng måste tolkas för att gå att använda. All kod som läste listan måste skrivas om |

Att ändra beteende är ett beslut, inte en refaktorering. I verkligheten frågar man först den som äger systemet (−150 kr: bugg eller feature?).

## Att fundera på

- Vad behöver ändras för en **sportlovsvecka** med eget pris? Hur många filer rör du?
- Är barnrabatten rätt placerad **efter** stammisrabatten? Vem bestämmer det?
- Är detta för mycket struktur för ett system med sex regler? När lönar det sig, och när är Pelles version faktiskt bättre?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
