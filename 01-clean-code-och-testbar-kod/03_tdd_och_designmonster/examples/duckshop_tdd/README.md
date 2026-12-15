# Gummiankshopen: tester som håller

Koden från [lektion 8](../../notes/12_enhetstester_fran_grunden.md) och [lektion 9](../../notes/13_tdd_red_green_refactor.md). Det är domänlogiken i en Blazor-webbshop för begagnade gummiankor: kundvagn, porto och rabattkuponger.

Blazor-sidan själv byggs inte här. Den ska vara tunn och bara visa det här: all uträkning ligger i `DuckShop`, utan webb, databas eller konsol, så att den går att testa direkt.

## Kom igång

Du behöver .NET 10 SDK.

```bash
dotnet test
```

Verkligt resultat när exemplet skapades (2026-12-14):

```
Passed!  - Failed: 0, Passed: 29, Skipped: 0, Total: 29
```

## Innehåll

| Fil | Lektion | Vad |
|---|---|---|
| `DuckShop/Cart.cs`, `CartItem.cs`, `Product.cs` | 8 | Kundvagnen. Max fem av samma anka. |
| `DuckShop.Tests/CartTests.cs` | 8 | Tester med gränsvärden, ett beteende per test. |
| `DuckShop.Tests/Ducks.cs` | 8 | Testdata: sortimentet på ett ställe. |
| `DuckShop.Tests/Demo/CoverageLiarTests.cs` | 8 | **Demo, skriv aldrig så här.** Ett test utan en enda `Assert`. |
| `DuckShop/ShippingCalculator.cs` | 9 | Portot. Fri frakt från 500 kr, annars efter vikt. Byggd med TDD. |
| `DuckShop.Tests/ShippingCalculatorTests.cs` | 9 | Testerna i den ordning de skrevs. |
| `DuckShop/Coupon.cs`, `DiscountCalculator.cs` | 9 | Rabattkuponger. Kata i par. |
| `DuckShop.Tests/DiscountCalculatorTests.cs` | 9 | Gränser: minsta köp och sista giltighetsdag. |

## Regler i butiken

- Max 5 av samma anka (de är begagnade).
- Porto: upp till 500 g kostar 39 kr, upp till 2 000 g 69 kr, över det 129 kr. Köper du för 500 kr eller mer är frakten gratis.
- Kupong: procent av varorna, minsta köp, giltig till och med sista dagen. Avrundas till hela kronor, halvor uppåt.

## Testtäckningens lögn (lektion 8)

Det finns ett test som kör nästan allt och kontrollerar ingenting:

```bash
dotnet test --filter "FullyQualifiedName~CoverageLiar" --collect:"XPlat Code Coverage"
```

Öppna `coverage.cobertura.xml` under `TestResults/`. När exemplet skapades stod där `line-rate="0.9795"` och `branch-rate="1"`, från ett enda test utan `Assert`. Täckning säger vad som **kördes**, inte vad som **kontrollerades**.

## Gör det själv

1. Ändra `Product.Price * Quantity` till `Product.Price` i `CartItem.cs`. Kör testerna. Är något rött? (Se övning 9 i lektion 8.)
2. Töm `ShippingCalculator.Calculate` så att den kastar `NotImplementedException`. Gör testerna gröna ett i taget.

<!-- nion-copyright -->
<sub>© 2025–2026 Nion Education. Alla rättigheter förbehållna. Fritt att läsa, men får inte användas av andra skolor eller utbildningsanordnare utan skriftligt tillstånd från Nion Education. Delar bygger på källor som anges i respektive dokument.</sub>
