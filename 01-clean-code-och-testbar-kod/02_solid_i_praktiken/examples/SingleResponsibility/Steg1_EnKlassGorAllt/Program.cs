Console.OutputEncoding = System.Text.Encoding.UTF8;

var processor = new GiftOrderProcessor();

processor.Process("Kalle", "Tåg", 3.5);
processor.Process("Lisa", "Docka", 1.2);

try
{
    processor.Process("Olle", "Raket", 25);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Avvisad: {e.Message}");
}

Console.WriteLine();
Console.WriteLine($"Registret ({GiftOrderProcessor.Orders.Count} order):");
foreach (var order in GiftOrderProcessor.Orders)
{
    Console.WriteLine($"  {order}");
}

// Fundera: hur testar du viktgränsen utan att skriva till konsolen
// och till en statisk lista som alla tester delar?
