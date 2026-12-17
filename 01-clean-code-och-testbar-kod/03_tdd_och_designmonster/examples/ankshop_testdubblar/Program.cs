using AnkDoubles;

var today = new DateOnly(2026, 12, 17);

Console.WriteLine("--- DUMMY: skickas med men används aldrig ---");
// Tom kundvagn: kassan kastar innan något annat händer, så betalningen får aldrig röras.
var withDummy = new CheckoutService(new FakeOrderRepository(), new DummyPaymentGateway(), new StubClock(today), new SpyConfirmationSender());
try { withDummy.Checkout(0m); }
catch (InvalidOperationException ex) { Console.WriteLine($"Kastade som väntat: {ex.Message} Dummyn rördes aldrig."); }

Console.WriteLine();
Console.WriteLine("--- STUB: ger färdiga svar ---");
var declined = new CheckoutService(new FakeOrderRepository(), new StubPaymentGateway(succeeds: false), new StubClock(today), new SpyConfirmationSender());
try { declined.Checkout(500m); }
catch (PaymentDeclinedException ex) { Console.WriteLine($"Stubben sa nej, så kassan kastade: {ex.Message} (inga riktiga pengar inblandade)"); }

Console.WriteLine();
Console.WriteLine("--- FAKE: enkel riktig implementation, vi frågar om tillstånd ---");
var fakeOrders = new FakeOrderRepository();
var withFake = new CheckoutService(fakeOrders, new StubPaymentGateway(succeeds: true), new StubClock(today), new SpyConfirmationSender());
var order = withFake.Checkout(1200m);
Console.WriteLine($"Finns ordern i fake-repositoryt? {fakeOrders.All().Any(o => o.Id == order.Id)} (datum {order.Date:yyyy-MM-dd}, klockan var en stub)");

Console.WriteLine();
Console.WriteLine("--- SPY: skriver upp vad som hände ---");
var spy = new SpyConfirmationSender();
new CheckoutService(new FakeOrderRepository(), new StubPaymentGateway(succeeds: true), new StubClock(today), spy).Checkout(300m);
Console.WriteLine($"Spionen såg {spy.Sent.Count} bekräftelse, på {spy.Sent[0].Total} kr.");

Console.WriteLine();
Console.WriteLine("--- MOCK: vi kontrollerar att anropet skedde ---");
var mock = new MockPaymentGateway();
new CheckoutService(new FakeOrderRepository(), mock, new StubClock(today), new SpyConfirmationSender()).Checkout(1200m);
Console.WriteLine($"Debiterades exakt en gång med 1200 kr? {mock.ChargedExactlyOnce(1200m)}");

var untouched = new MockPaymentGateway();
try { new CheckoutService(new FakeOrderRepository(), untouched, new StubClock(today), new SpyConfirmationSender()).Checkout(0m); }
catch (InvalidOperationException) { }
Console.WriteLine($"Tom kundvagn: rördes betalningen aldrig? {untouched.NeverCharged()}");

Console.WriteLine();
Console.WriteLine("Stub = INDATA till testet (den svarar). Mock = UTDATA vi kontrollerar (den blev anropad).");
Console.WriteLine("Föredra fake framför mock när du kan: tillstånd överlever en refaktorering, anrop gör det sällan.");
