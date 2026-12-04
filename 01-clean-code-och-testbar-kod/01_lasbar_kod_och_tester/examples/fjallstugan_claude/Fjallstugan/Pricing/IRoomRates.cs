namespace Fjallstugan.Pricing;

/// <summary>Grundpriset per natt för en rumstyp.</summary>
public interface IRoomRates
{
    decimal NightlyRate(RoomType roomType);
}
