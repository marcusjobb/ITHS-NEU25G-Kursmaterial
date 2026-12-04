# Dependency Inversion: från ett svärd till en arena

Tre steg, från en klass som skapar sitt eget beroende till ett litet arenaspel där allt kommer utifrån. Hör till [lektion 6 (ISP och DIP)](../../notes/06_isp_och_dip.md) och [lektion 7 (dependency injection)](../../notes/07_dependency_injection.md).

```bash
dotnet run --project Steg1_Hardkodat
dotnet run --project Steg2_EttInterface
dotnet run --project Steg3_Arena
dotnet test                       # 11 tester för arenan
```

Du behöver .NET 10 SDK.

## Steg 1: hårdkodat (`Steg1_Hardkodat`)

En hjälte som skapar sitt eget svärd:

```csharp
private readonly Sword sword = new(); // <-- beroendet sitter här, inbakat
```

Det fungerar. Men `Hero` beror nu på en **konkret** klass. Ge hjälten en klubba: då måste du ändra i `Hero`. Testa en attack där vapnet alltid gör 1 i skada: det går inte. Högnivåklassen (hjälten) beror på en detalj (svärdet).

## Steg 2: ett interface (`Steg2_EttInterface`)

En enda ändring. Vapnet kommer in genom konstruktorn, som ett `IWeapon`:

```csharp
public Hero(string name, int level, IWeapon weapon)
```

Nu beror både `Hero` och `Sword` på abstraktionen `IWeapon`. Pilarna har vänt: det är **Dependency Inversion**. Att vapnet skickas in genom konstruktorn kallas **constructor injection**. Vem som skickar in vad bestäms på ett ställe, `Program.cs`, som kallas **composition root**.

Tre hjältar, tre vapen, och `Hero.cs` ändrades inte en enda gång. Men nu kan vem som helst bära vad som helst.

## Steg 3: arenan (`Steg3_Arena`)

Tre klasser som slåss i en arena:

| Klass | Styrka per level | Kan bära |
|---|---|---|
| `Troll` | 4 | bara klubba |
| `Archer` | 2 | svärd eller pilbåge |
| `Mage` | 1 | svärd eller spells, aldrig pilbåge |

Skada per slag: **vapnets grundskada + styrka (level × styrka per level) + ett tärningsslag (1–6)**. Hälsa: 40 + 10 per level.

```
Steg3_Arena/
├── Weapons/      IWeapon, ITrollWeapon, IMageWeapon, IArcherWeapon, Club, Sword, Bow, Fireball
├── Characters/   Character (abstrakt), Troll, Mage, Archer
├── Fighting/     IDice, RandomDice (Singleton), Arena, FightResult
└── Program.cs    composition root
```

### Reglerna sitter i typerna

Varje klass tar emot sitt eget gränssnitt: `Troll` tar ett `ITrollWeapon`, `Mage` ett `IMageWeapon`. Svärdet implementerar både `IMageWeapon` och `IArcherWeapon`, men inte `ITrollWeapon`. Därför fungerar det här inte:

```csharp
var fel = new Mage("Merlin", level: 5, new Bow());
// error CS1503: cannot convert from 'Bow' to 'IMageWeapon'
```

Det behövs ingen `if`-sats, inget undantag och inget test. Kompilatorn säger nej. Små gränssnitt som beskriver *vem som får använda vad* är **ISP** i praktiken.

En spell (`Fireball`) är för arenan bara ännu ett vapen. Arenan behöver inte veta att det är magi.

### Tärningen är ett beroende

Slumpen är det svåraste att testa. Därför får `Arena` sin tärning utifrån, som ett `IDice`:

```csharp
public sealed class Arena(IDice dice)
```

I spelet är det en riktig tärning. I testerna är det `FixedDice(3)`, som alltid slår 3. Då går en hel strid att räkna ut för hand, och testet kan kontrollera exakt vem som vinner och efter hur många rundor.

### Singleton: okej, så länge ingen vet om det

`RandomDice` är en klassisk **Singleton**: privat konstruktor och en enda instans via `RandomDice.Instance` (med `Lazy<T>`, som är trådsäker).

```csharp
var arena = new Arena(RandomDice.Instance);   // Program.cs, och bara där
```

Poängen är var `Instance` anropas. Det sker **bara i composition root**. `Arena` vet inte att tärningen är en Singleton, den ser bara ett `IDice`.

Om `Arena` själv hade skrivit `RandomDice.Instance.Roll()` hade vi varit tillbaka i steg 1: ett dolt beroende som inte går att byta ut. En Singleton är inte farlig i sig. Det farliga är att anropa den direkt från koden som använder den.

I lektion 7 ser du samma sak med containern i .NET: `AddSingleton<IDice, RandomDice>()` ger en instans för hela programmet, utan att någon klass behöver en statisk `Instance`.

## Att prova själv

- 🟢 Lägg till ett nytt vapen, en `Dagger`, som både magiker och bågskytt kan bära. Hur många befintliga filer behöver du ändra?
- 🟢 Ge trollet en `Club` som gör mer skada på högre level. Var hör den logiken hemma?
- 🟡 Skriv ett test där bågskytten vinner mot trollet. Vilket tärningsvärde och vilka levels behövs?
- 🟡 Lägg till en `Healer` som bara kan bära stav (`IHealerWeapon`). Vilka filer rör du?
- 🔴 Låt magikern bära både svärd och en spell och växla mellan dem. Behöver `Arena` ändras? Behöver `Character` det?

<details>
<summary>Lösningsförslag</summary>

- `Dagger : IMageWeapon, IArcherWeapon`. Ingen befintlig fil ändras, bara en ny läggs till (Open/Closed).
- Skada som beror på level hör hemma i figuren, inte i vapnet: vapnet vet inte vem som bär det. Ett alternativ är att låta `IWeapon` få en metod `Damage(int strength)`, men då vet vapnet mer än det behöver.
- Med `FixedDice` kan du räkna ut striden på papper innan du skriver testet: hälsa, skada per slag, vem som slår först.
- `Healer` behöver en ny klass, ett nytt gränssnitt och ett nytt vapen. Arenan rörs inte.
- `Character` behöver ändras, eftersom den har ett vapen. Arenan behöver inte ändras, eftersom den bara anropar `Attack`. Det är tecknet på att ansvaret ligger rätt.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
