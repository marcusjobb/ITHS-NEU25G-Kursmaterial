// Tomtens första försök: tre aktörer i en metod.
// Fråga: vem ringer om raderna ändras?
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
