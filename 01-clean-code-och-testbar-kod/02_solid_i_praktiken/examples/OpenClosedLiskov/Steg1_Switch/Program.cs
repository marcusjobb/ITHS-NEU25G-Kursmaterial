Console.OutputEncoding = System.Text.Encoding.UTF8;

var calculator = new WrappingCalculator();

Gift[] gifts =
[
    new("Kalle", GiftType.Train, 4m),
    new("Lisa", GiftType.Doll, 1m),
    new("Olle", GiftType.Rocket, 10m)
];

foreach (var gift in gifts)
{
    try
    {
        Console.WriteLine($"{gift.Child}: {gift.Type} kostar {calculator.CostFor(gift)} kr att slå in");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{gift.Child}: {e.Message}");
    }
}

// Fråga: vad måste ändras för att raketen ska fungera?
// Svar: vi måste öppna WrappingCalculator, som redan är testad.
