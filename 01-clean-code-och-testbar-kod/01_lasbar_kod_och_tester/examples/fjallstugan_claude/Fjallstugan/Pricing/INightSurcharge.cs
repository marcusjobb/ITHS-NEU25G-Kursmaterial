namespace Fjallstugan.Pricing;

/// <summary>
/// Ett tillägg på en enskild natt, t.ex. helg eller jul.
/// Nya tillägg läggs till som nya klasser. Ingen befintlig kod behöver ändras (Open/Closed).
/// </summary>
public interface INightSurcharge
{
    string Name { get; }

    /// <summary>Tillägget i kronor för natten. 0 om tillägget inte gäller.</summary>
    decimal SurchargeFor(DateOnly night, decimal nightlyRate);
}
