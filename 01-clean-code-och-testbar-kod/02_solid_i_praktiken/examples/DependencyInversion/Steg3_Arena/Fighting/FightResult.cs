using Steg3_Arena.Characters;

namespace Steg3_Arena.Fighting;

/// <summary>Vem som vann, efter hur många rundor, och vad som hände.</summary>
public sealed record FightResult(Character Winner, int Rounds, IReadOnlyList<string> Log);
