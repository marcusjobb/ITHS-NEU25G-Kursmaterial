# Fjällstugan: Marcus version

Koden vi skrev live på lektionen fredag 4 december. Den är sparad som den blev, med stegen och de halvfärdiga idéerna kvar, för att visa hur en refaktorering ser ut på vägen.

Jämför med [Pelles original](../fjallstugan_original/) och [Claudes version](../fjallstugan_claude/).

```bash
dotnet build
dotnet test     # 6 karakteriseringstester
dotnet run --project Fjallstugan.csproj
```

Du behöver .NET 11 SDK.

## Vad som hände på vägen

- `BookingHandlerBase` är det första steget: Pelles `Boka` uppdelad i metoder, fortfarande med magiska tal.
- `BookingHandler` är nästa steg: namngivna konstanter, `IPriceRule` för helg och jul, och ett kvitto (`BookingReceipt`).
- `BookingRequest` med `BookingRequestBuilder` ersätter Pelles fem parametrar.
- Barnrabatten är 200 kr per natt, och priset kan inte längre bli negativt. Därför väntar testerna för 0 nätter 0 kr i stället för Pelles −150 kr.

## Att titta efter

- Vilka klasser och metoder används inte längre? (`IDiscountable`, `GetSpoiledBratDiscount`, `CalculateCostPerDays`)
- `bookings` och `newBookings` är fortfarande `static`. Vad händer om två tester körs samtidigt?
- Vad skiljer den här versionen från Claudes? Vilken skulle du helst lägga till en sportlovsvecka i?

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
