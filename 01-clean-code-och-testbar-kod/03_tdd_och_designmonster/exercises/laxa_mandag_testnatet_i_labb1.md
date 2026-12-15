# Läxa måndag: testnätet i Labb 1

Gummiankshopen har fått sin första storbeställning: femtio badankor till ett badhus. Systemet svarar "beställning mottagen" på allt, men ingen vet om summan stämmer. Du har Labb 1 att lämna in på söndag, och en sak som oroar: **vad händer om något går sönder utan att du märker det?**

Det här är ett arbete för dig och din Labb 1-kod. Ingen lärare behövs. Börja på 🟢.

> Dagens regel: ett test du aldrig sett rött litar du inte på.

---

## 🟢 1. Hur många tester har du?

Kör `dotnet test` i din Labb 1-lösning. Skriv ner: hur många tester, hur många gröna, hur många röda?

<details>
<summary>Lösningsförslag</summary>

Det finns inget rätt svar, men du ska kunna säga siffran utan att leta. Är den noll: det är det första du åtgärdar. Är några röda: ta reda på varför innan du gör något annat.

</details>

## 🟢 2. Se ett test rött

Välj ett test i din kod. Ändra det förväntade värdet så att det blir fel, kör, läs felmeddelandet, ändra tillbaka.

<details>
<summary>Lösningsförslag</summary>

Felmeddelandet ska visa `Expected` och `Actual`. Hittar du inte det, är testet kanske inte det du tror. Kontrollera att `Assert`-raden finns kvar.

</details>

## 🟢 3. Kolla täckningen

Projektet har paketet `coverlet.collector`. Kör:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Du får en fil `coverage.cobertura.xml` under `TestResults/`. Öppna den och leta efter `line-rate`. Vad står det?

<details>
<summary>Lösningsförslag</summary>

`line-rate="0.82"` betyder att 82 procent av raderna kördes av testerna. Det är ett mått på vad som **inte** testats, inte på hur bra testerna är: 100 procent med dåliga tester är sämre än 70 procent med bra. Använd siffran för att hitta oprövade ställen.

</details>

## 🟢 4. Vilken är din skörigaste klass?

Välj den klass i din kod du är mest rädd för att röra. Skriv en rad: *varför är den läskig?* Finns det tester för den?

<details>
<summary>Lösningsförslag</summary>

Vanliga svar: "den gör för mycket", "den skriver till konsolen", "den har en static lista". Det är samma smells som i vecka 49 och 50. Skriv ner klassens namn. Den ska få ett test i övning 5.

</details>

---

## 🟡 5. Ett test i den läskiga klassen

Skriv ett test för *en* metod i klassen från övning 4. Följ AAA, ge det ett namn med mönstret `Metod_Läge_FörväntatResultat`, och se det rött innan du litar på det.

<details>
<summary>Lösningsförslag</summary>

Går det inte att testa metoden, skriv ner varför. Det är värdefullt: det är oftast `Console`, `static` eller `new` av ett beroende. Det är precis vad Labb 1 vill att du upptäcker.

</details>

## 🔴 6. Fyll i en lucka

Hitta en gräns i din kod (en `if` med `<` eller `>=`). Skriv tre testfall: precis under, precis på och precis över. Blir något rött?

<details>
<summary>Lösningsförslag</summary>

Ofta blir det rött vid "precis på". Då har du hittat en av de vanligaste buggarna: `>` som skulle varit `>=`. Fråga dig själv: vad **sa kunden** egentligen?

</details>

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
