// Aktör: Släd-chefen. Ändras när släden ändras.
public sealed class SleighRules
{
    public const decimal MaxGiftWeightKg = 20m;

    public void EnsureFits(Gift gift)
    {
        if (gift.WeightKg > MaxGiftWeightKg)
        {
            throw new InvalidOperationException($"{gift.Child}s present {gift.Type} väger för mycket för släden.");
        }
    }
}
