namespace Fjallstugan.Bookings;

/// <summary>Talar om att en bokning är gjord. Konsolen i dag, kanske e-post i morgon.</summary>
public interface IBookingNotifier
{
    void BookingConfirmed(Booking booking);
}
