Console.OutputEncoding = System.Text.Encoding.UTF8;

var register = new InMemoryOrderRegister();
var service = new GiftOrderService(new SleighRules(), register, new ConsoleLabelPrinter());

service.Process(new Gift("Kalle", GiftType.Train, 3.5m));
service.Process(new Gift("Lisa", GiftType.Doll, 1.2m));

try
{
    service.Process(new Gift("Olle", GiftType.Rocket, 25m));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Avvisad: {e.Message}");
}

Console.WriteLine();
Console.WriteLine($"Registret ({register.Orders.Count} order):");
foreach (var gift in register.Orders)
{
    Console.WriteLine($"  {gift.Child}: {gift.Type} ({gift.WeightKg} kg)");
}
