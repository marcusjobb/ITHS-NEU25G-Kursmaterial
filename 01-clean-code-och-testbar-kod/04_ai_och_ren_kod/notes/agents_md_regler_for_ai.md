# AGENTS.md: reglerna AI:n läser innan den skriver en rad

Du har lärt dig att en bra prompt har fem delar: sammanhang, uppgift, regler, begränsningar och tester. Men vem orkar skriva *"en klass per fil, inga magiska tal, använd `decimal` för pengar"* i varje prompt, varje dag?

Svaret är en fil som AI-verktyget läser **själv**, varje gång du startar: `AGENTS.md`. Skriv reglerna en gång, och de gäller alla prompter i projektet.

Tänk på det som husreglerna på ett kollektiv. Du säger inte till varje ny inneboende att disken ska tas hand om samma dag. Det står på lappen på kylskåpet.

## Vem läser filen?

| Verktyg | Läser | Kommentar |
|---|---|---|
| **OpenCode** | `AGENTS.md` | Läser även `CLAUDE.md` om `AGENTS.md` saknas i mappen |
| **Codex** | `AGENTS.md` | Läser filerna från projektets rot ner till mappen du står i |
| **Claude Code** | `CLAUDE.md` | Skriv `@AGENTS.md` överst i `CLAUDE.md`, så läser den din `AGENTS.md` också |

Så en enda fil, `AGENTS.md`, räcker för tre verktyg. Det är poängen med att filen är ett öppet format och inte ett enda företags påhitt.

**Var lägger man den?** I projektets rotmapp, bredvid `.sln`-filen, och checkas in i git som all annan kod. Då får alla i gruppen samma regler, och AI:n beter sig likadant hos alla. Du kan också lägga en `AGENTS.md` i en undermapp. Den gäller då bara där, och den närmaste filen går före.

## Ett exempel: demoprojektet

Det här är filen vi använde när vi lät AI:n bygga presentinslagningen. Den är kort, och det är bra:

```markdown
# Rules

Ask me before coding if something is unclear, never guess

## coding

- avoid magic numbers
- respect DRY, SRP and SOC
- use clean code
- One file per class/interface
- Namespaces and folders per object type (interfaces, models, pocos etc)

## Tests

- All code should be testable 
- Always use edge cases in testing
```

Vi tar den rad för rad.

### `Ask me before coding if something is unclear, never guess`

Den viktigaste raden. Minns förmiddagens lärdom: AI:n gissar *självsäkert*. Valuta? Tak? Rea? Klockan? Den fyller luckorna utan att tveka. Med den här raden blir den i stället en praktikant som kommer och frågar. Du får en fråga och undviker sex gissningar.

### `avoid magic numbers`, `respect DRY, SRP and SOC`

Det här är termer du redan kan. AI:n kan dem också, så en kort påminnelse räcker. DRY är *Don't Repeat Yourself*, SRP *Single Responsibility Principle*, SoC *Separation of Concerns*.

### `use clean code`

Här ska vi vara ärliga: den raden är **för vag**. Vad betyder "clean code"? För dig är det en hel kurs, för AI:n är det ett ord. Den svarar med något som *ser* städat ut. Byt ut den mot konkreta regler, som du kan kontrollera (se förslagen längre ner).

> Tumregel: en regel är bra om du kan titta på koden och svara **ja eller nej**. "Använd clean code" går inte att svara ja eller nej på. "Metoder är högst 20 rader" går.

### `One file per class/interface`, `Namespaces and folders per object type`

Konkreta och kontrollerbara. Det här är kursens egen regel: en typ per fil, och mappar och namespace visar vad filen är (`Interfaces/`, `Models/`, `Services/`).

### `All code should be testable`, `Always use edge cases in testing`

Bra, och de passar ihop. Men "edge cases" är ett ord AI:n tolkar snällt. Du får oftast `null` och tom sträng, och inget mer. Räkna upp vad du menar (se nedan).

## Fler regler att stoppa in

Välj bland de här. Du behöver inte ha alla. **Tre bra regler slår trettio halvbra**, för AI:n tappar fokus när listan blir lång, precis som du.

### Arbetssätt

- `Ask me before coding if something is unclear, never guess`
- `Write the test list first (names only) and wait for my ok before writing code`
- `Work in small steps: one change at a time, and tell me what you changed`
- `Never change a test to make it pass. If you think the test is wrong, tell me why and ask`
- `Do not touch files outside the task, and do not reformat code you were not asked to change`
- `If you are not sure that a method or package exists, say so instead of guessing`

Den fjärde är guld. Ett rött test betyder att koden är fel eller att testet är fel, och det är *du* som avgör vilket. En AI som ändrar testet tills det blir grönt har bara tagit bort larmet.

### Kod

- `Use .NET 10 and C# 14, nullable reference types enabled`
- `Use decimal for money, never double or float`
- `No DateTime.Now, DateTime.UtcNow or Random in business logic. Inject IClock or similar`
- `Methods are at most 20 lines and have at most 3 parameters`
- `Use guard clauses (early return). No more than 2 levels of nesting`
- `Records for immutable data, classes for entities`
- `Constructor injection only. No static state that changes, no singletons by hand`
- `Never write an empty catch, and never catch Exception unless you rethrow`
- `Identifiers in English, user-facing text in Swedish, comments explain why and not what`

Se hur många av dem som kommer från kursen: `IClock` är lektion 10, "ingen föränderlig static" är lektion 11, guard clauses är antipattern-noten.

### Tester

- `Use xUnit. Name tests Method_Scenario_ExpectedResult`
- `Arrange, Act, Assert, with a blank line between the parts`
- `One logical assertion per test. No if, loop or try in a test`
- `Use Theory with InlineData for the same rule with different values`
- `Edge cases to always cover: null, empty, zero, negative, exactly at the limit, one below, one above, very large values, duplicates`
- `For dates and times: midnight, year change, leap day`
- `Prefer fakes over mocks. Verify state, not calls, unless the call itself is the point`

Där ser du vad "edge cases" kan betyda när man verkligen räknar upp det. Gränsvärden är favoriten: en regel som säger "över 500 kr" måste testas på 499, 500 och 501.

### Säkerhet och git

- `Never put passwords, API keys or personal data in code, tests or examples. Use configuration`
- `Do not commit or push. I do that myself`
- `Do not add a NuGet package without asking me first and telling me why`

Den sista kan spara dig mycket tid. En AI löser gärna ett litet problem genom att dra in ett paket med tvåhundra beroenden.

## Skriv inte så här

- **Romaner.** Ju längre filen är, desto mer glöms bort. Håll dig under en sida.
- **Önskningar.** "Try to write good code" är en önskan. "Methods are at most 20 lines" är en regel.
- **Motsägelser.** "Keep it simple" och "handle every edge case" drar åt olika håll. Bestäm vilken som vinner.
- **Allt på en gång.** Börja med fem rader. Varje gång AI:n gör något du ogillar: lägg till *en* regel. Filen växer av verkliga problem, inte av gissningar.

Det sista är det viktigaste. En bra `AGENTS.md` är en loggbok över misstag du inte vill se igen.

## Övning: gör din egen

1. Lägg `AGENTS.md` med de fem raderna ovan i ett tomt projekt.
2. Be AI:n: *"Skriv en klass som räknar ut priset för presentinslagning i en webbshop."* Notera vad den frågar om.
3. Ta bort filen och kör samma prompt igen. Vad skiljer?
4. Lägg tillbaka filen, och lägg till **en** regel som löser det värsta du såg. Kör igen.

Märker du skillnaden mellan körning 2 och 3 har du förstått varför filen finns.

## Koppla till Claude Code

Använder du Claude Code (se [installationsguiden](installera_ai_verktyg.md)) och vill dela samma regler, skapa en `CLAUDE.md` med den här raden överst:

```markdown
@AGENTS.md
```

Allt du skriver under den raden är sådant som bara gäller Claude Code. Reglerna i `AGENTS.md` läses in som de är.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
