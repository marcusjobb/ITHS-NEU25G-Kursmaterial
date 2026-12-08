// Kalkylatorn känner inte till några leksaker. Den frågar bara reglerna.
// Stängd för ändring, öppen för utökning: en ny leksak är en ny regel i listan.
public sealed class WrappingCalculator(IEnumerable<IWrappingRule> rules)
{
    public decimal CostFor(Gift gift) =>
        rules.FirstOrDefault(rule => rule.AppliesTo(gift))?.Cost(gift)
        ?? throw new InvalidOperationException($"Ingen inslagningsregel för {gift.Type}.");
}
