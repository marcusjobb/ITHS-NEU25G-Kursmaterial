# Lektion 1: Ni har sett verkligheten. Vad lärde den er?

Du har varit på LIA. Du har sett hur kod faktiskt ser ut när den har en deadline, en kund och tre olika utvecklare som har rört den under fem år. En del av det var vackert. En del av det fick dig att stänga laptopen och gå och hämta kaffe.

Den här kursen bygger på det du redan har sett. Du kan koda. Vi lägger ingen tid på att lära dig vad en metod är. Vi lägger tiden på frågan som skiljer en junior från en senior: **hur tänker man när man skriver kod som någon annan ska leva med?**

## Kursen på en minut

Kursen heter *Clean code och testbar kod*, 30 yhp. Den rör sig i fyra block:

| Block | Vad | Kursplanens mål |
|---|---|---|
| Läsbar kod | Refaktorering, code smells, namngivning | 4, 7, 16 |
| Testbar kod | Enhetstester, xUnit, TDD (Test Driven Development) | 2, 6, 12, 22 |
| Design | SOLID, design patterns, anti-patterns | 1, 5, 8, 13, 14 |
| System | Arkitektur, Docker, CI/CD (Continuous Integration / Continuous Delivery) | 3, 9, 10, 15, 23 |

Examinationen består av tre delar:

- **Labb 1**, i par: refaktorera en applikation med TDD och tillämpa SOLID och lämpliga design patterns.
- **Labb 2**, i grupp: bygg en webbtjänst med microservices.
- **Tentamen**: kursmål 1–6.

Datumen står i kursplanen på Classroom. De står inte här, för en anteckning med datum blir gammal fortare än man tror.

## LIA-scavenging

Förmiddagen handlar om att samla in det ni redan vet. I grupper om tre eller fyra plockar ni fram:

1. **Den värsta koden** du såg, eller skrev, på LIA. Vad gjorde den svår att jobba i?
2. **Den bästa koden.** Vad gjorde den lätt?
3. **En vana i teamet** som höjde eller sänkte kvaliteten. Code review? Ingen code review? En regel som alla följde, eller en som ingen följde?

Spelreglerna är viktiga:

- **Ingen kod kopieras från arbetsplatsen.** Skriv från minnet, i pseudokod. Ni har troligen skrivit på sekretessavtal, och det gäller fortfarande.
- **Inga företagsnamn och inga kollegors namn.** Vi pratar om kod och vanor, inte om människor.
- **Din egen kod räknas.** Det är ofta där de ärligaste exemplen finns.

## Vad exemplen brukar ha gemensamt

När lapparna kommer upp på tavlan brukar de hamna i två högar.

**Tekniska problem**: metoder på 400 rader, variabler som heter `data2`, en klass som gör allt, kod som bara funkar om man kör den i rätt ordning, tester som ingen vågar köra.

**Mänskliga problem**: "vi fixar det sen", ingen tid för review, en person som är den enda som förstår modulen, en deadline som flyttades fram men inte omfånget.

Lägg märke till att den andra högen nästan alltid orsakar den första. Dålig kod är sällan skriven av dåliga utvecklare. Den är skriven av rimliga utvecklare under orimliga förutsättningar. Det är därför den här kursen handlar lika mycket om *beslut* som om *kod*.

## Vad betyder "clean"?

Det finns minst tre sätt att definiera det, och de säger olika saker:

1. > "Any fool can write code that a computer can understand. Good programmers write code that humans can understand."
   >
   > Martin Fowler, *Refactoring* (1999)

   Fokus: **läsaren**. Koden är en text till en människa som råkar gå att köra.

2. **Clean code är kod som är billig att ändra.** Fokus: **ekonomi**. Det spelar ingen roll hur vacker koden är om varje ändring tar en vecka.

3. **Clean code är kod som följer reglerna**: SOLID, DRY (Don't Repeat Yourself), korta metoder. Fokus: **regler**.

Den tredje är den farligaste, och den vanligaste. Regler är verktyg för att nå 1 och 2, inte mål i sig. Ni kommer att se kod som följer varenda regel och ändå är omöjlig att jobba i: tolv lager abstraktion för att räkna ut en summa. Och ni kommer att se kod som bryter mot flera regler men som alla i teamet förstår på fem minuter.

**Clean är en egenskap hos kod i ett sammanhang.** Ett skript som körs en gång har andra krav än ett betalsystem som ska leva i tio år. Det är omdömet att se skillnaden som den här kursen tränar.

## Frågor att fundera på

- Kan kod vara clean och ändå fel för teamet?
- På din LIA-plats: vem bestämde vad som var "bra kod"? Stod det någonstans, eller satt det i väggarna?
- Vad är skillnaden mellan **smak** och **kvalitet**? Hur vet du vilken du argumenterar för i en code review?

## Till eftermiddagen

Efter lunch ärver ni ett system. Fjällstugans bokningssystem skrevs 2014 av Pelle. Det fungerar. Kunderna betalar. Pelle har slutat. Fortsättning i [Lektion 2: Vad kostar dålig kod?](02_vad_kostar_dalig_kod.md)

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
