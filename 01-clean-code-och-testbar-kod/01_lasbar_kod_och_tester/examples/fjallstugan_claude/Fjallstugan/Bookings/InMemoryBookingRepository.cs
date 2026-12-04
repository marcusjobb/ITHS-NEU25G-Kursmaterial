namespace Fjallstugan.Bookings;

/// <summary>Sparar bokningar i minnet. Inte static: varje instans har sin egen lista, så testerna stör inte varandra.</summary>
public sealed class InMemoryBookingRepository : IBookingRepository
{
    private readonly List<Booking> bookings = [];

    public void Add(Booking booking) => bookings.Add(booking);

    public IReadOnlyList<Booking> All() => bookings.AsReadOnly();
}
