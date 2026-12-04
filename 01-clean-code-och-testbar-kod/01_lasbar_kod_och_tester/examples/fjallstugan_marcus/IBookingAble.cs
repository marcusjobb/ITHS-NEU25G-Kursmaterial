namespace Fjallstugan
{
    public interface IBookingAble
    {
        decimal Book(BookingRequest request);
    }
}