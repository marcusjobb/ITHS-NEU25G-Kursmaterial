using Fjallstugan.Bookings;
using Fjallstugan.Pricing;

namespace Fjallstugan.Tests;

public class BookingServiceTests
{
    private readonly InMemoryBookingRepository repository = new();
    private readonly SpyNotifier notifier = new();
    private readonly BookingService service;

    public BookingServiceTests()
    {
        service = new BookingService(PriceCalculator.CreateDefault(), repository, notifier);
    }

    [Fact]
    public void Book_SavesBookingWithPrice()
    {
        var request = new BookingRequest("Anna", new DateOnly(2026, 12, 7), 2, RoomType.Standard);

        Booking booking = service.Book(request);

        Assert.Equal(1790m, booking.Price.Total);
        Assert.Equal([booking], repository.All());
    }

    [Fact]
    public void Book_NotifiesOnce()
    {
        var request = new BookingRequest("Anna", new DateOnly(2026, 12, 7), 2, RoomType.Standard);

        Booking booking = service.Book(request);

        Assert.Equal([booking], notifier.Confirmed);
    }

    [Fact]
    public void Repositories_DoNotShareBookings()
    {
        // Pelles static List delades av alla. Här har varje repository sin egen lista.
        var other = new InMemoryBookingRepository();

        service.Book(new BookingRequest("Anna", new DateOnly(2026, 12, 7), 2, RoomType.Standard));

        Assert.Empty(other.All());
    }

    private sealed class SpyNotifier : IBookingNotifier
    {
        public List<Booking> Confirmed { get; } = [];

        public void BookingConfirmed(Booking booking) => Confirmed.Add(booking);
    }
}
