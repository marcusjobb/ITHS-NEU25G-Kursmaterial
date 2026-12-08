// Aktör: den som äger flödet. Ändras bara om ordningen ändras.
public sealed class GiftOrderService(SleighRules sleighRules, IOrderRegister register, ILabelPrinter printer)
{
    public void Process(Gift gift)
    {
        sleighRules.EnsureFits(gift);
        register.Add(gift);
        printer.Print(gift);
    }
}
