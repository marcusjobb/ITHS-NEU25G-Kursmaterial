using Steg3_Arena.Fighting;

namespace Steg3_Arena.Tests;

/// <summary>En fejkad tärning som alltid slår samma värde. Möjlig bara för att Arena beror på IDice.</summary>
internal sealed class FixedDice(int value) : IDice
{
    public int Roll() => value;
}
