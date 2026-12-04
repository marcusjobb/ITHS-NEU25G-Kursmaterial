namespace Fjallstugan.Bookings;

/// <summary>Var bokningarna sparas. Pelles <c>static List&lt;string&gt;</c> blir ett utbytbart beroende.</summary>
public interface IBookingRepository
{
    void Add(Booking booking);
    IReadOnlyList<Booking> All();
}
