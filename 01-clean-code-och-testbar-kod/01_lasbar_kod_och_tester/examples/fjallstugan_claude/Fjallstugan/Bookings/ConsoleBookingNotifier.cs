using System.Globalization;

namespace Fjallstugan.Bookings;

/// <summary>Skriver bekräftelsen till konsolen, alltid med svenskt format oavsett vilken dator det körs på.</summary>
public sealed class ConsoleBookingNotifier : IBookingNotifier
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    public void BookingConfirmed(Booking booking) =>
        Console.WriteLine(string.Format(
            Swedish,
            "Bokat: {0}, {1:yyyy-MM-dd}, {2} nätter, {3:N2} kr",
            booking.Request.GuestName,
            booking.Request.CheckIn,
            booking.Request.Nights,
            booking.Price.Total));
}
