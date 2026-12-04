namespace Fjallstugan;

public record BookingRequest(
    string Name,
    DateTime StartDay,
    int DaysStaying,
    RoomType RoomType,
    bool Discount,  bool HasChildren)
{
}