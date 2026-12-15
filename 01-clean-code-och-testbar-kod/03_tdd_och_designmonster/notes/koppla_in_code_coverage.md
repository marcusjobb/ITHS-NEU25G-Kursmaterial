# Koppla in code coverage: vilka NuGet-paket, var de ska ligga och hur du läser rapporten

Gummiankshopen har tester. Men hur mycket av koden körs egentligen när testerna går? Det svarar **code coverage** (testtäckning) på. Här sätter vi upp den, gratis, och lär oss läsa siffrorna utan att bli lurade av dem.

## 1. Vilka NuGet-paket behövs

Fyra paket i **testprojektet**:

| Paket | Vad det gör |
|-------|-------------|
| `Microsoft.NET.Test.Sdk` | Gör att `dotnet test` och din IDE hittar testerna |
| `xunit` (v2) eller `xunit.v3.mtp-off` (v3) | Testramverket med `[Fact]` och `[Theory]` |
| `xunit.runner.visualstudio` | Adaptern som låter IDE:n och `dotnet test` köra xUnit |
| `coverlet.collector` | Mäter vilka rader och grenar som körs under testerna |

Dessutom ett **verktyg** (inget NuGet i projektet, installeras en gång på datorn):

| Verktyg | Vad det gör |
|---------|-------------|
| `dotnet-reportgenerator-globaltool` | Gör mätningen (en XML-fil) till en HTML-sida du kan läsa |

Välj **antingen** xUnit v2 (`xunit`) **eller** v3 (`xunit.v3.mtp-off`). Aldrig båda i samma lösning, se felet i avsnitt 3.

## 2. Var ska paketen ligga

Paketen ligger i **testprojektet**, aldrig i projektet du testar.

```mermaid
flowchart LR
    Tests["DuckShop.Tests<br/>xunit, coverlet, Test.Sdk, runner"] -->|referens| App["DuckShop<br/>inga testpaket"]
    WebTests["DuckShop.Web.Tests<br/>xunit, coverlet, Test.Sdk, runner"] -->|referens| Web["DuckShop.Web<br/>inga testpaket"]
    Web -->|referens| App
```

Lägg till dem från terminalen, i **testprojektets** mapp, så vet du säkert var de hamnar:

```bash
cd DuckShop.Tests
dotnet add package Microsoft.NET.Test.Sdk
dotnet add package xunit
dotnet add package xunit.runner.visualstudio
dotnet add package coverlet.collector
```

Installera rapportverktyget en gång:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Det som kan gå fel är att paketen hamnar i fel projekt. I NuGet-fönstret i Rider och Visual Studio väljer du vilket projekt paketet ska läggas i, och det står inte alltid rätt från början. Kolla alltid att det är `.Tests`-projektet som är valt innan du trycker Install.

## 3. Felet "Ambiguous reference: Xunit.FactAttribute"

Om du får det felet ligger testpaketen i **fler än ett** projekt. Testprojektet refererar din kod, och paketen i din kod följer då med till testprojektet. Då finns `FactAttribute` två gånger, ofta från både xUnit v2 och v3.

Lösningen är att öppna `.csproj`-filen för projektet som **inte** är ett testprojekt och ta bort `PackageReference`-raderna för `xunit`, `coverlet.collector`, `Microsoft.NET.Test.Sdk` och `xunit.runner.visualstudio`. Testpaketen ska bara finnas i `.Tests`.

## 4. Kör testerna och mät

Stå i mappen där din solution ligger:

```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

Det kör testerna som vanligt och skapar en fil `coverage.cobertura.xml` under `TestResults/<långt-id>/`. Den är svår att läsa, så vi gör en rapport av den:

```bash
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:coveragereport
```

Öppna `coveragereport/index.html` i webbläsaren.

Sparar du rapporten i git: lägg `TestResults/` och `coveragereport/` i `.gitignore`.

## 5. Så läser du rapporten

Överst ser du tre siffror:

| Siffra | Betyder |
|--------|---------|
| **Line coverage** | Hur många rader som kördes minst en gång |
| **Branch coverage** | Hur många `if`-, `else`- och `switch`-vägar som kördes |
| **Method coverage** | Hur många metoder som anropades |

Under dem står en tabell med en rad per klass. Klicka på en klass och du ser koden: **grön** rad kördes, **röd** rad kördes aldrig.

Börja med de röda raderna. De är ställen där ingen test skulle märka om du gjorde fel.

Branch coverage säger mer än line coverage. En rad som `if (alder >= 18) return true;` kan vara körd (grön) fast bara en av de två vägarna testats.

## 6. Siffran kan ljuga

100 % täckning betyder att alla rader har **körts**. Det betyder inte att något har **kontrollerats**.

**Code coverage bryr sig inte om dina asserts.** Verktyget räknar bara vilka rader som kördes. Det tittar aldrig på om testet kontrollerar något. Det här testet ger exakt lika hög täckning som ett bra test:

```csharp
[Fact]
public void IsAdult_runs_but_checks_nothing()
{
    var sut = new AgeCheck();

    sut.IsAdult(18);   // ingen Assert
}
```

Testet blir grönt och raderna i `IsAdult` blir gröna i rapporten, trots att det aldrig kontrollerar vad metoden svarar. Skulle metoden returnera fel värde märker ingen det.

Ett test utan `Assert` kör koden och ger hög täckning, men fångar inga fel. Det är därför vi testar gränsvärden:

```csharp
[Theory]
[InlineData(17, false)]  // strax under gränsen
[InlineData(18, true)]   // exakt på gränsen
[InlineData(19, true)]   // strax över gränsen
public void IsAdult_edge_cases(int age, bool expected)
{
    var sut = new AgeCheck();

    var actual = sut.IsAdult(age);

    Assert.Equal(expected, actual);
}
```

Ändrar du `>=` till `>` i koden går täckningen inte ner alls, men raden `(18, true)` blir röd i testlistan. Det är gränsvärdet som fångar felet, inte täckningen.

Använd täckningen för att **hitta det du glömt testa**, inte som ett betyg på testerna.

## 7. Alternativ

- **Rider och Visual Studio** har inbyggd coverage (dotCover i Rider, Code Coverage i Visual Studio Enterprise). Båda kräver licens, så de är inte gratis för alla.
- **Microsoft.Testing.Extensions.CodeCoverage** är Microsofts egen och gratis, men passar Microsoft Testing Platform och inte VSTest-läget i det här exemplet.
- **I en pipeline** (lektion 20 om CI/CD) kör du samma två kommandon och sparar `coveragereport/` som artefakt.

## Frågor att fundera på

1. Du har 100 % täckning. Kan koden fortfarande ha en bugg? Hur? (Tänk på vad coverage gör med asserts.)
2. Vad är skillnaden mellan line coverage och branch coverage? Ge ett exempel med en `if`.
3. Du får felet `Ambiguous reference: Xunit.FactAttribute`. Vilket projekt öppnar du först, och vad letar du efter?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
