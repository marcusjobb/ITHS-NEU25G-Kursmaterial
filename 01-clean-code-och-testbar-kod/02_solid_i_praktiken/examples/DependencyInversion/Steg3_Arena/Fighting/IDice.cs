namespace Steg3_Arena.Fighting;

/// <summary>Slumpen som ett beroende. Arenan vet inte om tärningen är riktig eller fejkad.</summary>
public interface IDice
{
    /// <summary>Ett slag med en sexsidig tärning: 1–6.</summary>
    int Roll();
}
