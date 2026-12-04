namespace Fjallstugan;

public class Program
{
    public static void Main()
    {
        BookingHandler handler = new();

        BookingRequest anna = new BookingRequestBuilder()
            .WithName("Anna")
            .WithStartDay(new DateTime(2026, 3, 2))
            .WithDaysStaying(3)
            .WithRoomType(RoomType.Single)
            .WithDiscount(false)
            .Build();

        handler.Book(anna);

        BookingRequest bertil = new BookingRequestBuilder()
            .WithName("Bertil")
            .WithStartDay(new DateTime(2026, 3, 6))
            .WithDaysStaying(2)
            .WithRoomType(RoomType.Double)
            .WithDiscount(true)
            .Build();

        handler.Book(bertil);

        BookingRequest cecilia = new BookingRequestBuilder()
            .WithName("Cecilia")
            .WithStartDay(new DateTime(2026, 3, 1))
            .WithDaysStaying(7)
            .WithRoomType(RoomType.Deluxe)
            .WithDiscount(true)
            .Build();

        handler.Book(cecilia);

        BookingRequest andersson = new BookingRequestBuilder()
            .WithName("Familjen Andersson")
            .WithStartDay("2026-12-23")
            .WithDaysStaying(7)
            .WithRoomType(RoomType.Double)
            .WithDiscount(true)
            .WithChildren(true)
            .Build();

        decimal anderssonPrice = handler.Book(andersson);
        BookingReceipt anderssonReceipt = handler.CreateReceipt(andersson);

        Console.WriteLine();
        Console.WriteLine("Sparade bokningar:");
        foreach (string b in BookingHandler.bookings)
        {
            Console.WriteLine(b);
        }

        Console.WriteLine();
        Console.WriteLine("Nya bokningar:");
        foreach (Booking b in BookingHandler.newBookings)
        {
            Console.WriteLine($"{b.Name};{b.Date:yyyy-MM-dd};{b.DaysStaying};{b.totalPrice}");
        }

        Console.WriteLine();
        Console.WriteLine(anderssonReceipt);
    }
}
