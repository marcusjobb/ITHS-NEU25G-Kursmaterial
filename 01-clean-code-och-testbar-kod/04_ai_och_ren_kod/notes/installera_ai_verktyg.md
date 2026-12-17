# Installera AI-kodverktyg: OpenCode, Claude Code och Codex

I lektion 13 prompar vi AI för att få testbar kod, och i [AGENTS.md-noten](agents_md_regler_for_ai.md) lär du dig skriva reglerna den ska följa. Då behöver du ett verktyg att prova med. Den här guiden visar tre, och du behöver bara **ett**.

| Verktyg | Kostnad | Passar när du … |
|---|---|---|
| **OpenCode** | Gratis att installera. Går att koppla till gratismodeller via OpenRouter | vill prova utan att betala |
| **Claude Code** | **Kräver betalkonto** (se nedan) | har, eller vill skaffa, ett betalt Claude-abonnemang |
| **Codex** | **Kräver betalkonto** (se nedan) | har, eller vill skaffa, ett betalt ChatGPT-abonnemang |

> **Viktigt:** både Claude Code och Codex kräver ett betalkonto. Det räcker inte med ett gratiskonto. Har du inget betalkonto, börja med OpenCode och gratismodellerna. Du missar ingenting i kursen: allt vi gör fungerar med vilket som.

**Innan du börjar:** lägg inte in personuppgifter eller känsliga uppgifter i prompten. Det gäller alla AI-tjänster, även gratisvarianter. Och kontrollera alltid versionen i verktygets officiella dokumentation, för det här går fort.

## Alternativ 1: OpenCode (gratis att komma igång)

**OpenCode** är ett AI-kodverktyg som körs i terminalen. Det är öppen källkod, och du kan koppla det till olika AI-leverantörer. Den här delen visar hur du installerar det och hur du kopplar ett gratis OpenRouter-konto.

Du behöver en terminal. På Windows kan du använda PowerShell, men installationsskriptet kräver Git Bash eller WSL. Du behöver också ett konto på OpenRouter, som är gratis.

### OpenCode, steg 1: Installera OpenCode

Dokumentationen på [opencode.ai/docs](https://opencode.ai/docs/) är den officiella källan. Kontrollera versionen där innan du installerar.

**macOS och Linux, installationsskript:**

```bash
curl -fsSL https://opencode.ai/v2/install | bash
```

**macOS och Linux, pakethanterare:** välj en av dessa, om du redan har den installerad.

| Pakethanterare | Plattform | Kommando |
|---|---|---|
| Homebrew | macOS, Linux | `brew install anomalyco/tap/opencode-v2` |
| mise | macOS, Linux | `mise use -g opencode` (kräver mise 2026.10.9 eller senare) |
| AUR (paru eller yay) | Arch Linux | `paru -S opencode-beta` eller `yay -S opencode-beta` |

**Node.js krävs för npm, pnpm, yarn och bun-varianterna.** Installera Node.js (en LTS-version från [nodejs.org](https://nodejs.org/)) först och kontrollera med `node --version`. Sedan:

```bash
npm install -g @opencode/cli
```

pnpm och yarn fungerar på samma sätt, men kommandona skiljer sig från npm. Bun är en egen körmiljö och behöver inte Node.js, men kontrollera dess installationsguide.

**Windows:** det finns ingen officiell installation via winget, Chocolatey eller Scoop. Så här gör du:

1. Ladda ner OpenCode från dokumentationen, välj x64 eller ARM64 beroende på din dator.
2. Packa upp zip-filen.
3. Lägg `opencode.exe` i en mapp som finns med i PATH.
4. Öppna en ny terminal och kör `opencode --version`.

Steg 3 och 4 är inte beskrivna i den officiella dokumentationen, så kontrollera dem själv. Om kommandot inte hittas är det oftast PATH som saknas. Ett alternativ är att köra installationen i WSL och följa macOS/Linux-stegen. Windows-varianten med npm kräver också Node.js.

**Äldre version 1:** `npm install -g opencode-ai` installerar version 1. Kontrollera vilken version som gäller för kursen innan du väljer.

### OpenCode, steg 2: Starta OpenCode i din projektmapp

```bash
cd sökvägen/till/ditt/projekt
opencode
```

### OpenCode, steg 3: Koppla OpenRouter

1. Gå till [openrouter.ai/settings/keys](https://openrouter.ai/settings/keys) och skapa en API-nyckel med **Create API Key**. Nyckeln börjar med `sk-or-v1-`. Spara den, den visas bara en gång.
2. I OpenCode skriver du `/connect` och söker efter **OpenRouter**.
3. Klistra in nyckeln när du blir ombedd.
4. Skriv `/models` och välj en modell.

Tips: om inga modeller dyker upp, starta om OpenCode helt.

### OpenCode, steg 4: Gratis modeller

Gratismodeller på OpenRouter har suffixet `:free` i sitt namn. Listan ändras ofta, så kontrollera den själv på [openrouter.ai/collections/free-models](https://openrouter.ai/collections/free-models). Den listan visade 16 modeller i november 2026, rankade efter hur mycket de används. Några exempel:

| Modell (slug) | Leverantör |
|---|---|
| `google/gemma-4-26b-a4b-it:free` | Google |
| `nvidia/nemotron-3-ultra-550b-a55b:free` | NVIDIA |
| `cohere/north-mini-code:free` | Cohere |

I OpenCode skriver du `openrouter/` framför slugen, till exempel `openrouter/google/gemma-4-26b-a4b-it:free`.

Om en modell inte längre finns i listan, välj en annan. Det är vanligt att gratismodeller byts ut.

### OpenCode, steg 5: Gränser för gratiskonton

- **20 förfrågningar per minut** och **50 per dag** per modell.
- Misslyckade förfrågningar räknas också mot dagsgränsen.
- Med ett gratiskonto gäller gränserna ovan. Efter ett engångsköp på **10 USD i krediter** höjs dagsgränsen till 1 000 förfrågningar per dag.

### OpenCode: kontroll innan du börjar arbeta

- Skriv en enkel fråga, till exempel "Vad gör filen Program.cs?", och kontrollera att svaret stämmer med koden.
- Om svaret är tomt eller ett felmeddelande visas, kontrollera nyckeln och att rätt modell är vald.

## Alternativ 2: Claude Code (kräver betalkonto)

**Claude Code** är Anthropics AI-kodverktyg för terminalen. Du loggar in med ditt Claude-konto, och det måste vara ett **betalt** abonnemang (Pro, Max, Team eller Enterprise) eller ett Anthropic Console-konto med krediter. Ett gratis claude.ai-konto räcker inte. Kontrollera vad som gäller idag på [code.claude.com/docs](https://code.claude.com/docs/en/setup).

**macOS, Linux och WSL:**

```bash
curl -fsSL https://claude.ai/install.sh | bash
```

**Windows, PowerShell:**

```powershell
irm https://claude.ai/install.ps1 | iex
```

Installationen visar ingen förloppsindikator medan den laddar ner. När den är klar: öppna en **ny** terminal och kontrollera:

```bash
claude --version
```

**Starta och logga in:**

```bash
cd sökvägen/till/ditt/projekt
claude
```

Första gången öppnas webbläsaren så att du kan logga in. Starta alltid i projektmappen, för det är där `CLAUDE.md` och koden finns.

**Använder du AGENTS.md?** Claude Code läser `CLAUDE.md`, inte `AGENTS.md`. Skapa en `CLAUDE.md` med raden `@AGENTS.md` överst, så läser den din fil. Se [AGENTS.md-noten](agents_md_regler_for_ai.md).

## Alternativ 3: Codex (kräver betalkonto)

**Codex** (OpenAI Codex CLI) är OpenAI:s AI-kodverktyg för terminalen. Du loggar in med ett **betalt ChatGPT-abonnemang** (Plus, Pro, Business, Edu eller Enterprise). Det går också att använda en API-nyckel från OpenAI, men det kräver extra inställningar och kostar per användning. Ett gratis ChatGPT-konto är inte det som verktyget är gjort för. Kontrollera vad som gäller idag på [github.com/openai/codex](https://github.com/openai/codex).

**Med npm** (kräver Node.js, en LTS-version från [nodejs.org](https://nodejs.org/), kontrollera med `node --version`):

```bash
npm install -g @openai/codex
```

**macOS med Homebrew:**

```bash
brew install --cask codex
```

**Windows, PowerShell:**

```powershell
powershell -ExecutionPolicy ByPass -c "irm https://chatgpt.com/codex/install.ps1 | iex"
```

**Starta och logga in:**

```bash
cd sökvägen/till/ditt/projekt
codex
```

Välj **Sign in with ChatGPT** när du blir ombedd. Codex läser `AGENTS.md` direkt, så din fil fungerar utan ändringar.

## Så vet du att det fungerar

Oavsett verktyg: be det förklara något i ditt projekt, till exempel *"Vad gör filen Program.cs?"*, och kontrollera att svaret stämmer med koden. Stämmer det inte, eller kommer inget svar, kontrollera inloggningen och att rätt modell är vald.

## Fastnat?

- **Kommandot hittas inte** (`claude`, `codex`, `opencode`): stäng terminalen och öppna en ny. Hjälper inte det är det nästan alltid `PATH` som saknas.
- **Windows:** om installationsskriptet krånglar, kör i WSL och följ Linux-stegen.
- **Gratis eller betalt?** Betalar du inte, använd OpenCode med en gratismodell. Det är fullt tillräckligt för kursen.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
