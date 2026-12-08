// Aktör: Nissarna. Ändras när etiketten ändras (till exempel en gran).
public interface ILabelPrinter
{
    void Print(Gift gift);
}

public sealed class ConsoleLabelPrinter : ILabelPrinter
{
    public void Print(Gift gift)
    {
        Console.WriteLine($"*** TILL {gift.Child.ToUpper()} ***");
        Console.WriteLine($"Innehåll: {gift.Type}");
        Console.WriteLine();
    }
}
