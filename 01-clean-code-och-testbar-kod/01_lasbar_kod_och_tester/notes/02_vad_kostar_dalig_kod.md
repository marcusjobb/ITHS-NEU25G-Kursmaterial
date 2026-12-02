# Lektion 2: Vad kostar dålig kod?

På förmiddagen samlade vi in det ni sett på LIA. Nu ska vi sätta ett pris på det. För "dålig kod" är inget estetiskt problem. Det är ett ekonomiskt problem, och ibland ett väldigt dyrt sådant.

## Teknisk skuld: en metafor som blivit missförstådd

Ward Cunningham myntade begreppet 1992. Idén: att leverera kod som ännu inte speglar hur man egentligen förstår problemet är som att **ta ett lån**. Du får fart nu. Men du betalar ränta varje gång någon måste jobba i den koden, tills du betalar av lånet genom att skriva om den.

Det Cunningham *inte* sa var att det är okej att skriva slarvig kod. Det är där metaforen ofta missbrukas. Skilj på två saker:

| Teknisk skuld | Röra |
|---|---|
| Ett medvetet beslut: "vi tar genvägen nu och vet varför" | Ingen bestämde något, det bara blev så |
| Någon vet var skulden finns | Ingen vet var minorna ligger |
| Det finns en plan, eller i alla fall en anteckning | "Vi fixar det sen" |

Skuld kan vara ett klokt beslut. Röra är aldrig det. När du på nästa LIA hör "det där är teknisk skuld", fråga: *vem tog lånet, och när ska det betalas?*

## 1 augusti 2012: Knight Capital

Knight Capital var en av de största aktörerna på den amerikanska aktiemarknaden. Den 1 augusti 2012 skulle ny handelskod ut på åtta servrar. Deployen gjordes för hand.

Den nådde sju av dem.

Den nya koden återanvände en gammal flagga. På de sju uppdaterade servrarna betydde flaggan "använd den nya funktionen". På den åttonde servern, som fortfarande hade den gamla koden, betydde samma flagga något annat: den slog på **Power Peg**, en funktion som inte hade använts sedan **2003**. Koden hade aldrig tagits bort. Den låg bara där, död, i nio år.

När börsen öppnade kl. 09:30 började Power Peg handla. Den köpte och sålde, om och om igen, utan att någonsin stanna. Det tog **45 minuter** innan det var stoppat. Förlusten blev **över 460 miljoner dollar**. Knight behövde räddas av investerare inom en vecka och köptes upp året efter.

Titta på vad som gick fel:

| I koden | I processen |
|---|---|
| Död kod som låg kvar i nio år | Manuell deploy, för hand till varje server |
| En flagga med två betydelser | Ingen kontroll att alla servrar hade samma version |
| | Ingen snabb väg att stänga av |

Inget av det här är exotiskt. Död kod, återanvända flaggor och manuella deployer finns på nästan varje arbetsplats. Skillnaden är bara vad som står på spel när det smäller.

*Källa: SEC (U.S. Securities and Exchange Commission), utredningen om Knight Capital Americas LLC, oktober 2013.*

## Fjällstugans bokningssystem

Nu till ert system. Fjällstugan hyr ut stugor. Bokningssystemet skrevs 2014 av Pelle. Det fungerar, kunderna betalar, och ingen har klagat. Pelle har slutat.

Ni har fått en uppgift: **lägg till barnrabatt**. Här är metoden ni måste ändra i.

```csharp
public class BokningsHanterare
{
    public static List<string> bokningar = new List<string>();

    public decimal Boka(string n, DateTime d, int a, int t, bool f)
    {
        decimal tot = 0;
        for (int i = 0; i < a; i++)
        {
            decimal p = 0;
            if (t == 1) p = 895;
            else if (t == 2) p = 1295;
            else if (t == 3) p = 2450;

            var dag = d.AddDays(i);
            if (dag.DayOfWeek == DayOfWeek.Friday || dag.DayOfWeek == DayOfWeek.Saturday)
                p = p * 1.25m;
            tot += p;
        }
        if (a >= 7) tot = tot * 0.9m; // veckorabatt
        if (f) tot = tot - 150;
        bokningar.Add(n + ";" + d.ToShortDateString() + ";" + a + ";" + tot);
        Console.WriteLine("Bokat: " + n + " " + tot + " kr");
        return tot;
    }
}
```

Läs den en gång till. Hur lång tid tog det innan du förstod vad `f` betyder? Gissade du rätt? (Pelle menade "stammis". Det står ingenstans.)

## Smell-jakt

Ett *code smell* är inte ett fel. Det är en signal om att något kan bli dyrt. Begreppet kommer från Kent Beck och Martin Fowler, och Fowlers bok *Refactoring* (1999) har en hel katalog. Ni behöver inte kunna katalogen utantill. Ni behöver kunna se ett smell och fråga: *vad kostar det här mig?*

För varje smell ni hittar i `Boka`, svara på tre frågor:

1. **Vad** är det? Ge det ett namn.
2. **Vad kostar det?** Vilken ändring blir dyrare eller farligare på grund av det?
3. **Fixa nu, senare eller aldrig?** Motivera.

Försök hitta minst fem innan du öppnar lösningsförslaget.

<details>
<summary>Lösningsförslag</summary>

Det här är *en* möjlig lista. Har ni hittat andra, eller prioriterat annorlunda med ett bra resonemang, är det lika rätt.

| Smell | Vad det kostar | Förslag |
|---|---|---|
| Kryptiska namn: `n`, `d`, `a`, `t`, `f` | Varje läsare måste gissa. Barnrabatten blir en sjätte parameter i samma stil | **Nu.** Billigt och ofarligt med en IDE |
| Typkod som `int` (`t == 1`) | Ingen vet vilka rumstyper som finns. Ett nytt rum kräver ändring mitt i prislogiken | Senare, när rumstyperna ändras |
| Magiska tal: `895`, `1.25m`, `0.9m`, `150`, `7` | Priserna går inte att hitta eller ändra utan att läsa all kod | Nu för de tal barnrabatten påverkar |
| Flagg-argument (`bool f`) | Metoden gör två saker beroende på en bool. Nästa flagga gör det värre | **Nu**, innan barnrabatten blir flagga nummer två |
| Flera ansvar: pris, lagring och utskrift i samma metod | Går inte att räkna ut ett pris utan att spara en bokning och skriva till konsolen. Omöjligt att testa rent | Nu, åtminstone att bryta ut prisberäkningen |
| Publik statisk lista | Delat tillstånd. Vem som helst kan ändra den, och tester påverkar varandra | Senare |
| Bokningen sparas som en sträng med semikolon | Datumformatet beror på datorns språkinställning | Dokumentera nu, fixa senare |

**Buggen som kanske inte är en bugg:** en stammis som bokar 0 nätter får priset −150 kr. Är det en bugg? Antagligen. Men innan ni rättar den: finns det någon annan del av systemet, eller en kund, som förlitar sig på det beteendet? Det är fredagens fråga.

</details>

## Prioritera: vad fixar ni, och vad låter ni vara?

Ni har en dag på er innan barnrabatten ska ut. Ni kan inte fixa allt, och ni ska inte heller försöka. Här är tre frågor som brukar hjälpa:

- **Vilka smells måste bort för att ni ska våga göra ändringen?** De är en del av uppgiften, inte en extra kostnad.
- **Vilka är fula men ofarliga?** Låt dem vara. Skriv en rad om dem i backloggen.
- **Vilka ligger utanför det ni rör?** Scoutregeln säger "lämna koden lite bättre än du hittade den". Lite. Inte hela lägret.

Den som städar allt på en gång utan säkerhetsnät är inte noggrann. Den är farlig. Hur man skaffar sig ett säkerhetsnät är fredagens lektion.

## Frågor att fundera på

- Vilket smell i `Boka` är farligast för barnrabatten? Varför just det?
- Vad är skillnaden mellan teknisk skuld och röra? Ge ett exempel från din LIA på var och en.
- Knight Capital hade kod som "inte användes". Hur vet man att kod verkligen är död?
- Hur skulle du veta att du inte har förstört något när du städar i `Boka`?

Fortsättning: [Lektion 3: Säkerhetsnät](03_sakerhetsnat_med_tester.md)

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
