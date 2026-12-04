namespace Fjallstugan.Pricing;

/// <summary>En rad på kvittot: vad det är och hur mycket.</summary>
public sealed record PriceLine(string Name, decimal Amount);
