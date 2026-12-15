# Läxa fredag: Labb 1 i mål, och en försmak

Det är fredag och Labb 1 ska in på söndag kväll. Gummiankshopens beställningar växer, med kuponger och porto och julrea, och nu börjar du känna igen mönstret: *samma* `new` på tio ställen och en lista som alla når.

Det är bra. Det är precis vad du ska bli bra på att se. Du har torsdagens anteckningar: [Repository och test doubles](../notes/14_repository_uow_test_doubles.md) och [Factory och Singleton](../notes/15_factory_och_singleton.md). Börja på 🟢. Ingen lärare behövs.

> Går något sönder: ta ett steg tillbaka och kör testerna. De säger vad.

---

## 🟢 1. Labb 1-koll

Gå igenom din Labb 1 mot uppgiftsbeskrivningen. Skriv en lista med varje krav och bocka av: finns det kod? finns det test?

<details>
<summary>Lösningsförslag</summary>

Gör det som en tabell: krav, kod, test. En tom ruta i "test" är din att-göra-lista för helgen.

</details>

## 🟢 2. Hitta `static` tillstånd

Sök i din kod efter `static` och `Instance`. Skriv ner varje träff som ändrar något (en lista, en räknare). Kan två tester störa varandra via den?

<details>
<summary>Lösningsförslag</summary>

En `static List<...>` som tester lägger saker i delas mellan alla tester. Det är ett *delat tillstånd*, och det gör att testerna kan gå sönder beroende på ordning. Lösningen är att få in listan utifrån (som ett repository) i stället.

</details>

## 🟢 3. Hitta spridda `new`

Sök efter `new` av samma klass på flera ställen. Vilken klass skapas på mest ställen?

<details>
<summary>Lösningsförslag</summary>

Räkna träffarna. Mer än tre ställen för samma klass med samma argument är en kandidat för en **factory** (en plats som bestämmer hur objektet skapas). Hör det ihop med vilken typ som ska skapas? Då är det ännu mer troligt.

</details>

## 🟢 4. Testlista

Skriv en lista på fem saker din kod måste klara och som ännu inte har något test. En rad per punkt, inga detaljer.

<details>
<summary>Lösningsförslag</summary>

Exempel: "tom lista ger 0", "negativt belopp kastar", "två lika bokningar ger två rader". Listan är din testplan. Ta den översta och skriv testet först (TDD).

</details>

---

## 🟡 5. Byt listan mot ett interface

Hitta en lista som din kod använder direkt. Gör ett interface (`IXxxRepository`), flytta listan in i en `InMemoryXxxRepository`, ta in interfacet i konstruktorn. Kör testerna: de ska vara gröna *utan att ändras*.

<details>
<summary>Lösningsförslag</summary>

```csharp
public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> All();
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);
    public IReadOnlyList<Order> All() => orders;
}
```

Blir något test rött efter bytet testade det implementationen, inte beteendet. Det är ett bra fynd, och värt att skriva i din reflektion.

</details>

## 🔴 6. Ersätt en riktig sak med en falsk

Din kod skriver till konsolen eller skickar något. Skapa ett interface för det och en egen `Fake...`-klass som sparar anropen i en lista. Skriv ett test som kontrollerar att rätt sak "skickades".

<details>
<summary>Lösningsförslag</summary>

```csharp
public interface IOrderNotifier
{
    void OrderConfirmed(Order order);
}

public sealed class FakeNotifier : IOrderNotifier
{
    public List<Order> Sent { get; } = [];

    public void OrderConfirmed(Order order) => Sent.Add(order);
}
```

Testet skapar tjänsten med `FakeNotifier`, anropar den och kontrollerar `Sent`. Det är en **fake**. Ett bibliotek som NSubstitute kan göra samma sak med färre rader, men du ska förstå vad det gör innan du använder det.

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
