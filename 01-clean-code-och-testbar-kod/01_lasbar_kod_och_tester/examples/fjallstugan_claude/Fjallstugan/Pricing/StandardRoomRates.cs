namespace Fjallstugan.Pricing;

/// <summary>Fjällstugans prislista. Samma priser som i Pelles kod.</summary>
public sealed class StandardRoomRates : IRoomRates
{
    public decimal NightlyRate(RoomType roomType) => roomType switch
    {
        RoomType.Standard => 895m,
        RoomType.Family => 1295m,
        RoomType.Suite => 2450m,
        _ => throw new ArgumentOutOfRangeException(nameof(roomType), roomType, "Okänd rumstyp.")
    };
}
