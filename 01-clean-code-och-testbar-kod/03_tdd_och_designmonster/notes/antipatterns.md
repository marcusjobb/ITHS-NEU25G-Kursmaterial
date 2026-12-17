# Antipatterns: motsatsen till designmönster

Ett designmönster är en lösning på ett problem som många stött på, med ett namn så att vi kan prata om den. Ett **antipattern** är en lösning som *också* många hamnat i, som känns smart när man skriver den och ger mardrömmar sex månader senare.

Det är ingen slarvig kod av okunskap. Det är en välkänd fälla med ett namn. Och det är goda nyheter, för kan du namnet kan du känna igen fällan *innan* du kliver i den.

## Katten och fönstret

Det finns en klassisk anekdot om ett kontor där fönstren stod öppna och drog in kyla på vintern. Lösningen som växte fram: en katt satte sig vid fönstret när det var kallt, och folk som gick förbi öppnade och stängde fönstret åt katten efter behov.

Det fungerade. Kylan minskade. Men ingen byggde en riktig stängningsmekanism, och alla anpassade sig runt katten utan att fråga *varför* fönstret måste stängas för hand varje gång.

Det är ett antipattern: en lösning som "råkar funka" för att alla anpassar sig runt ett olöst problem. Ett designmönster är motsatsen, en strukturerad, namngiven och begriplig lösning.

## De sex vanligaste

| Antipattern | Kort | Motmedel |
|---|---|---|
| **God Object** | En klass vet och gör allt | SRP: ett ansvar per klass |
| **Spaghetti Code** | Allt anropar allt, inga lager | Extrahera metoder, inför lager |
| **Copy-Paste Programming** | Kopierar i stället för att återanvända | DRY: en metod med parametrar |
| **Magic Numbers** | Tal och texter utan förklaring | Namngivna konstanter, `enum` |
| **Deep Nesting** | Pilformad kod, if i if i if | Guard clauses |
| **Lava Flow** | Död kod som ingen vågar ta bort | Tester, och sedan radera |

Vi går igenom dem en i taget: först det dåliga, sedan det bättre.

## 1. God Object

En klass som vet för mycket och gör för mycket. Den samlar ansvar som egentligen tillhör andra.

**Dåligt:**

```csharp
public class ApplicationManager
{
    // Användare
    public void CreateUser(string name, string email) { /* ... */ }
    public bool AuthenticateUser(string email, string password) { /* ... */ }

    // Ordrar
    public void PlaceOrder(int userId, List<int> productIds) { /* ... */ }
    public decimal CalculateOrderTotal(int orderId) { /* ... */ }

    // Lager
    public void UpdateStock(int productId, int quantity) { /* ... */ }

    // Rapporter och databas
    public void SendWeeklyEmailReport() { /* ... */ }
    public void BackupDatabase() { /* ... */ }
    // ... 47 metoder till
}
```

En ändring i e-postutskicket rör samma klass som en ändring i orderberäkningen. Alla ändrar samma fil, så git-konflikterna blir vardag. Du kan inte testa `CalculateOrderTotal` utan att dra med hela klassens övriga beroenden. Ingen vågar röra den.

**Bättre:** en klass per ansvar, ihopkopplade med dependency injection:

```csharp
public class UserService
{
    public void Create(string name, string email) { /* ... */ }
    public bool Authenticate(string email, string password) { /* ... */ }
}

public class OrderService
{
    public void Place(int userId, List<int> productIds) { /* ... */ }
    public decimal CalculateTotal(int orderId) { /* ... */ }
}

public class InventoryService
{
    public void UpdateStock(int productId, int quantity) { /* ... */ }
}
```

**Hur du känner igen den:** klassnamn som slutar på `Manager`, `Helper` eller `Handler`, och en fil du scrollar i en minut för att hitta metoden.

## 2. Spaghetti Code

Ingen tydlig struktur. Kontrollflödet hoppar åt alla håll, och du kan inte följa tråden. Typiska tecken: UI-kod som anropar databasen direkt, affärsregler gömda i knapphändelser, och globala variabler som delas mellan orelaterade delar.

**Dåligt:**

```csharp
public void ProcessPayment(Order order, string cardNumber, bool isVip, bool hasDiscount)
{
    decimal amount = order.Total;
    if (isVip)
    {
        if (hasDiscount)
        {
            amount = amount * 0.8m;
            if (amount > 5000)
            {
                amount = amount - 200;
                if (cardNumber.StartsWith("4"))
                {
                    amount = amount * 0.95m;
                }
            }
        }
        else
        {
            amount = amount * 0.9m;
        }
    }
    else if (hasDiscount)
    {
        amount = amount * 0.85m;
    }
    ChargeCard(cardNumber, amount);
}
```

**Bättre:** extrahera varje logikblock till en metod, och namnge den efter *vad* den gör, inte *hur*:

```csharp
public void ProcessPayment(Order order, string cardNumber, bool isVip, bool hasDiscount)
{
    decimal amount = CalculateDiscountedAmount(order.Total, isVip, hasDiscount, cardNumber);
    ChargeCard(cardNumber, amount);
}

private decimal ApplyMembershipDiscount(decimal total, bool isVip) =>
    isVip ? total * 0.90m : total;

private decimal ApplyCampaignDiscount(decimal amount, bool hasDiscount) =>
    hasDiscount ? amount * 0.85m : amount;
```

Nu kan du *testa* varje rabatt för sig. Det var inte möjligt när allt låg i en klump.

## 3. Copy-Paste Programming

Att kopiera en bit kod och ändra lite, i stället för att abstrahera. Bryter mot **DRY** (*Don't Repeat Yourself*). Hittar du en bugg i en kopia måste du komma ihåg alla andra, och det är den du glömmer.

**Dåligt:**

```csharp
public decimal CalculateVatForFood(decimal price)
{
    decimal vatRate = 0.12m;
    decimal vatAmount = price * vatRate;
    return Math.Round(vatAmount, 2);
}

public decimal CalculateVatForBooks(decimal price)
{
    decimal vatRate = 0.06m;
    decimal vatAmount = price * vatRate;
    return Math.Round(vatAmount, 2);
}
```

**Bättre:** det som skiljer blir en parameter:

```csharp
public decimal CalculateVat(decimal price, decimal vatRate) =>
    Math.Round(price * vatRate, 2);

public static class VatRates
{
    public const decimal Food = 0.12m;
    public const decimal Books = 0.06m;
    public const decimal Standard = 0.25m;
}
```

**Koppling till veckan:** kuponger i ankshopens factory-demo är samma sak. När kunskapen om hur en kupong ser ut ligger kopierad på flera ställen blir ändringen en jakt. Det har ett eget namn, **Shotgun Surgery**: en liten ändring kräver att du öppnar tio filer. Factoryn var kuren.

## 4. Magic Numbers

Hårdkodade tal eller texter utan förklaring. Sex månader senare vet ingen, inte ens du, vad `3` eller `"PROC_CMPLT"` betyder.

**Dåligt:**

```csharp
if (user.Role == 3) { /* ... */ }          // Vad är 3?
if (status == "PROC_CMPLT") { /* ... */ }  // Vad betyder detta?
return (DateTime.Now - lastActivity).TotalSeconds < 86400;
```

**Bättre:** ge värdet ett namn, med en konstant eller en `enum`:

```csharp
if (user.Role == UserRole.Admin) { /* ... */ }

public const int MaxInactiveSeconds = 86400; // 24 timmar
```

Fråga dig: *"Om jag läser det här om sex månader, förstår jag vad värdet betyder?"* Är svaret nej, ge det ett namn.

## 5. Deep Nesting

Många nästlade `if`-satser bildar en pil som pekar åt höger, och logiken blir svår att följa.

**Dåligt:**

```csharp
public string GetUserDiscount(User user, Order order)
{
    if (user != null)
    {
        if (user.IsActive)
        {
            if (order != null)
            {
                if (order.Total > 1000)
                {
                    return user.IsPremium ? "20% premium" : "10% stororder";
                }
                return "Ingen rabatt";
            }
            return "Ingen order";
        }
        return "Inaktiv användare";
    }
    return "Ingen användare";
}
```

**Bättre:** **guard clauses**, tidiga returer för specialfallen. Huvudlogiken hamnar sist, utan nästling:

```csharp
public string GetUserDiscount(User user, Order order)
{
    if (user == null) return "Ingen användare";
    if (!user.IsActive) return "Inaktiv användare";
    if (order == null) return "Ingen order";
    if (order.Total <= 1000) return "Ingen rabatt";

    return user.IsPremium ? "20% premium" : "10% stororder";
}
```

Tumregel: högst 2–3 nivåer. Och guard clauses är lättare att testa, för varje rad blir ett eget testfall.

## 6. Lava Flow

Död kod som ingen vågar ta bort, för ingen vet längre om den används eller varför den finns. Den har stelnat som lava: svår att röra utan att riskera att något går sönder.

**Kuren:** testtäckning. Är testerna gröna när du tagit bort koden var den faktiskt död. Utan tester är rädslan berättigad, och det är ett skäl till att vi testar. (Minns lektion 8: täckningen kan ljuga om testerna saknar `Assert`, så *bra* tester, inte bara många.)

## Antipatterns i designmönstrens värld

Mönstren kan själva bli antipatterns.

- **Golden Hammer:** när du har en hammare ser allt ut som en spik. Att tvinga in Singleton, Factory eller Repository överallt "för att det är ett mönster" är samma fälla. Fråga alltid: *vilket problem löser det här, hos oss, nu?* Har du inget problem har du ingen lösning att motivera.
- **Singleton med föränderligt tillstånd:** i lektion 11 såg vi hur en global `GlobalSettings.Instance` gjorde testerna *flaky*. Singleton är så ofta missbrukat att många kallar det ett antipattern i sig. Livslängden `AddSingleton` i DI-containern är något helt annat och är oftast fin.
- **Static som delas av alla:** `static List<string> Cart` i en webbapp delas av alla besökare.

## Proffsens tips

Använd namnen i kodgranskningen, och var snäll när du gör det. Det är skillnad på *"den här koden är dålig"* och *"här har vi en God Object, ska vi dela den?"*. Det första är en åsikt om personen, det andra är ett förslag med ett namn. Som med en kladdkaka: man säger inte att bakverket är misslyckat, man säger att kakan behöver en kvart till i ugnen.

## Kunna till tentan

Du ska kunna säga **vad** ett antipattern är, **vad det används till att prata om**, och **känna igen det i ett kodutdrag**. Kan du peka på en klass med 47 metoder och säga "God Object", eller på `if (x == 3)` och säga "Magic Number", är du framme.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
