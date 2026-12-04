namespace Fjallstugan;

/// <summary>
/// En önskad bokning. Ogiltiga värden stoppas här, så att resten av systemet kan lita på dem.
/// </summary>
public sealed record BookingRequest
{
    public BookingRequest(
        string guestName,
        DateOnly checkIn,
        int nights,
        RoomType roomType,
        bool isRegularCustomer = false,
        bool hasChildren = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guestName);
        ArgumentOutOfRangeException.ThrowIfLessThan(nights, 1);
        if (!Enum.IsDefined(roomType))
        {
            throw new ArgumentOutOfRangeException(nameof(roomType), roomType, "Okänd rumstyp.");
        }

        GuestName = guestName;
        CheckIn = checkIn;
        Nights = nights;
        RoomType = roomType;
        IsRegularCustomer = isRegularCustomer;
        HasChildren = hasChildren;
    }

    public string GuestName { get; }
    public DateOnly CheckIn { get; }
    public int Nights { get; }
    public RoomType RoomType { get; }
    public bool IsRegularCustomer { get; }
    public bool HasChildren { get; }

    /// <summary>Datumet för varje natt i bokningen, från incheckningen och framåt.</summary>
    public IEnumerable<DateOnly> EachNight() =>
        Enumerable.Range(0, Nights).Select(CheckIn.AddDays);
}
