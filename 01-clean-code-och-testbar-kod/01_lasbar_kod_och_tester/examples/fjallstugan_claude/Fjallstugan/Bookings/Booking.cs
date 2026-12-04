using Fjallstugan.Pricing;

namespace Fjallstugan.Bookings;

/// <summary>En genomförd bokning: vad kunden bad om och vad det kostade.</summary>
public sealed record Booking(BookingRequest Request, PriceBreakdown Price);
