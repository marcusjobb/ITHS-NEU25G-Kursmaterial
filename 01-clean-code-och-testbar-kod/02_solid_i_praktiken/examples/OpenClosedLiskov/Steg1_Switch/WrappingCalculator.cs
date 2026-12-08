// Tomtens första försök. Metoden är testad och fungerar, men tomten säger:
// "Vi ska göra raketer. De kräver särskild inslagning."
// Då måste någon ÖPPNA den här metoden och ändra den. Varje ny leksak är en ny chans
// att råka förstöra de gamla.
public sealed class WrappingCalculator
{
    public decimal CostFor(Gift gift) => gift.Type switch
    {
        GiftType.Doll => 5m,
        GiftType.Train => 12m,
        GiftType.Book => 3m,
        _ => throw new InvalidOperationException($"Ingen inslagningsregel för {gift.Type}.")
    };
}
