using Fjallstugan.Pricing;

namespace Fjallstugan.Bookings;

/// <summary>
/// Pelles <c>Boka</c>, uppdelad. Tjänsten samordnar: räkna, spara, meddela. Varje steg görs av någon annan (Single Responsibility).
/// </summary>
public sealed class BookingService
{
    private readonly PriceCalculator priceCalculator;
    private readonly IBookingRepository repository;
    private readonly IBookingNotifier notifier;

    public BookingService(PriceCalculator priceCalculator, IBookingRepository repository, IBookingNotifier notifier)
    {
        this.priceCalculator = priceCalculator;
        this.repository = repository;
        this.notifier = notifier;
    }

    public Booking Book(BookingRequest request)
    {
        var booking = new Booking(request, priceCalculator.Calculate(request));
        repository.Add(booking);
        notifier.BookingConfirmed(booking);
        return booking;
    }
}
