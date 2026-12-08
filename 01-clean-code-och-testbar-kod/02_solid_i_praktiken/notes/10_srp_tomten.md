# SRP med tomtens verkstad: vem ringer?

Det är december och tomtens verkstad är på gränsen till sammanbrott. Beställningarna rasar in, nissarna skriver etiketter för hand och släden är redan överlastad. Tomten har satt en IT-nisse på uppgiften: *"Gör ordersystemet rent, innan julafton."* Det är du.

SOLID är fem principer som Robert C. Martin samlade i början av 2000-talet (namnet myntades av Michael Feathers). Den här veckan handlar det inte om att rabbla dem, utan om att veta **vilket problem** varje princip löser, och när den gör mer skada än nytta. Vi börjar med S.

## "En sak" är fel definition

Den vanligaste förklaringen är "en klass ska göra en sak". Den är nästan oanvändbar. Att packa ett paket är en sak. Att skriva en etikett är en sak. Att räkna kilon är också en sak.

Martin har själv skärpt formuleringen i *Clean Architecture* (2017): **en modul ska ha ett, och bara ett, skäl att ändras**, och han menar *en aktör*: en person eller grupp som kan be om en ändring. Fråga därför inte "vad gör klassen?" utan **"vem ringer om den måste ändras?"**

## Tomtens första försök

Så här ser ordersystemet ut när det kommer till dig:

```csharp
public class GiftOrderProcessor
{
    public static List<string> Orders = new();

    public void Process(string child, string gift, double weightKg)
    {
        // Släd-chefen: får släden plats?
        if (weightKg > 20)
        {
            throw new InvalidOperationException("För tungt för släden");
        }

        // Tomtemor: bokföring
        Orders.Add($"{child}: {gift} ({weightKg} kg)");

        // Nissarna: etiketten
        Console.WriteLine($"*** TILL {child.ToUpper()} ***");
        Console.WriteLine($"Innehåll: {gift}");
    }
}
```

Metoden fungerar. Men fyra saker är fel, och alla har med *vem som ringer* att göra.

| Del av metoden | Aktör | Typisk ändring |
|---|---|---|
| Viktgränsen | **Släd-chefen** | "Nya släden tål 25 kg" |
| `Orders.Add` | **Tomtemor** (registret) | "Vi ska spara i en databas" |
| `Console.WriteLine` | **Nissarna** (paketeringen) | "Etiketten ska ha en gran på" |

Tre aktörer i en metod. När nissarna vill ha en gran på etiketten måste någon öppna samma metod som bestämmer vad släden tål. Så lyckas man en fredag eftermiddag ändra viktgränsen när man egentligen skulle ändra en etikett.

Det finns också ett praktiskt problem: hur testar du viktgränsen? Du kan inte köra `Process` utan att skriva till konsolen och till en statisk lista som alla tester delar.

## Uppdelningen

Varje aktör får en egen klass. En fjärde klass samordnar.

```csharp
public sealed record Gift(string Child, GiftType Type, decimal WeightKg);

public enum GiftType { Doll, Train, Book, Rocket }

public sealed class SleighRules
{
    public const decimal MaxGiftWeightKg = 20m;

    public void EnsureFits(Gift gift)
    {
        if (gift.WeightKg > MaxGiftWeightKg)
        {
            throw new InvalidOperationException($"{gift.Type} väger för mycket för släden.");
        }
    }
}

public interface IOrderRegister
{
    void Add(Gift gift);
}

public interface ILabelPrinter
{
    void Print(Gift gift);
}

public sealed class GiftOrderService(SleighRules sleighRules, IOrderRegister register, ILabelPrinter printer)
{
    public void Process(Gift gift)
    {
        sleighRules.EnsureFits(gift);
        register.Add(gift);
        printer.Print(gift);
    }
}
```

`GiftOrderService` ändras bara om *själva flödet* ändras ("skicka även ett meddelande till tomtemor"). Det har en egen aktör: den som äger ordningen.

### Vinsten: nu går det att testa

```csharp
[Fact]
public void Process_TooHeavyGift_IsNeitherRegisteredNorLabelled()
{
    var register = new FakeRegister();
    var printer = new FakePrinter();
    var service = new GiftOrderService(new SleighRules(), register, printer);

    Assert.Throws<InvalidOperationException>(() =>
        service.Process(new Gift("Kalle", GiftType.Train, 25m)));

    Assert.Empty(register.Added);
    Assert.Empty(printer.Printed);
}
```

`FakeRegister` och `FakePrinter` är små klasser i testprojektet som bara samlar det de får i en lista. Testet kräver ingen konsol och ingen databas. Det är vad *dependency inversion* ger oss, och det kommer i lektion 6.

## SRP kan överdrivas

Den som delar upp allt får klasser med tre rader och ett flöde som går att följa bara med en debugger. Tumregel: dela när **två olika aktörer** har skäl att ändra samma kod, inte innan. En klass med tre metoder för *samma* aktör är oftast bra som den är.

## Övning: vem ringer?

🟢 Ta en klass du minns från LIA eller ett eget projekt. Lista dess publika metoder. Skriv för varje metod vem som skulle ringa om den behövde ändras. Hur många aktörer hittar du?

🟡 Tomten kommer med fyra önskemål. Vilken klass (eller vilka) ändrar du för var och en?
1. Släden tål 25 kg.
2. Beställningarna ska sparas i en fil i stället för i minnet.
3. Etiketten ska skrivas på engelska för barn utomlands.
4. Du ska logga varje order till tomtemor *också* vid fel.

🔴 `GiftOrderService.Process` anropar `EnsureFits` först, och sedan `register.Add`. Om `printer.Print` kastar ett undantag är gåvan redan registrerad men ingen etikett finns. Är det ett SRP-problem, eller ett annat problem? Vem äger ordningen?

<details>
<summary>Lösningsförslag</summary>

🟡
1. `SleighRules`. Ändra konstanten. Ingen annan klass berörs.
2. Ny klass som implementerar `IOrderRegister`. `GiftOrderService` ändras inte.
3. En ny `ILabelPrinter` (till exempel `EnglishLabelPrinter`). Vilken som används bestäms där ni skapar `GiftOrderService`.
4. `GiftOrderService`. Det är flödet som ändras, och flödet är dess ansvar. Det är ett bra tecken att ingen av de andra tre klasserna rörs.

🔴 Det är inte SRP (varje del har fortfarande en aktör) utan ett **konsistensproblem**: flödet gör flera steg som inte hänger ihop. Den som äger flödet, alltså `GiftOrderService`, måste bestämma vad som ska hända om steg tre går fel: skriva ut etiketten först, eller ta bort ordern igen, eller köra om. Det finns inget givet svar, men det är *den klassens* beslut, och det är bra att det finns ett ställe att fatta det på.

</details>

## Frågor att fundera på

1. Vem är aktören i det system du jobbar med just nu?
2. Är `GiftOrderService` ett SRP-brott, eftersom den anropar tre saker?
3. När är det klokare att lämna en klass med två skäl att ändras?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
