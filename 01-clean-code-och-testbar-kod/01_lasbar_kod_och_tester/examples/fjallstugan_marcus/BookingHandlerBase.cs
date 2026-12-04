using System.Globalization;

namespace Fjallstugan
{
    public class BookingHandlerBase
    {
        public static List<string> bookings = [];
        public static List<Booking> newBookings = [];

        private static (decimal price, decimal totalPrice) CalculateCostPerDays(DateTime startDay, int daysStaying, decimal price, decimal totalPrice)
        {
            bool hasWeekend = false;
            decimal weekPrice = price;
            for (int i = 0; i < daysStaying; i++)
            {
                var dag = startDay.AddDays(i);

                if (dag.DayOfWeek == DayOfWeek.Friday || dag.DayOfWeek == DayOfWeek.Saturday)
                {
                    if (!hasWeekend)
                    {
                        price *= 1.25m;
                        hasWeekend = true;
                    }
                }
                else
                {
                    price = weekPrice;
                }
                totalPrice += price;
            }

            return (price, totalPrice);
        }

        private static decimal GetChildDiscount(bool hasChildren, decimal totalprice)
        {
            if (hasChildren)
                totalprice -= 50;
            return totalprice;

            // return hasChildren ? (totalprice - 50) : totalprice;
            // ternary if
        }

        public decimal Book(BookingRequest request)
        {
            decimal totalPrice = 0;
            decimal price = GetPrice(request.RoomType);

            (price, totalPrice) = CalculateCostPerDays(request.StartDay, request.DaysStaying, price, totalPrice);

            totalPrice = GetWeekDiscount(request.DaysStaying, totalPrice);
            totalPrice = GetMemberDiscount(request.Discount, totalPrice);
            totalPrice = GetChildDiscount(request.HasChildren, totalPrice);

            bookings.Add(request.Name + ";" + request.StartDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" + request.DaysStaying + ";" + totalPrice);
            newBookings.Add(new BookingBuilder()
                .WithName(request.Name)
                .WithDate(request.StartDay)
                .WithDaysStaying(request.DaysStaying)
                .WithTotalPrice(totalPrice)
                .Build());
            Console.WriteLine("Bokat: " + request.Name + " " + totalPrice + " kr");

            if (totalPrice < 0)
                totalPrice = 0;

            return totalPrice;
        }

        private decimal GetMemberDiscount(bool discount, decimal totalPrice)
        {
            if (discount) totalPrice -= 150;
            return totalPrice;
        }

        private decimal GetPrice(RoomType roomType)
        {
            return roomType switch
            {
                RoomType.Single => 895,
                RoomType.Double => 1295,
                RoomType.Deluxe => 2450,
                _ => 895,
            };
        }

        private decimal GetWeekDiscount(int daysStaying, decimal totalPrice)
        {
            if (daysStaying >= 7) totalPrice *= 0.9m; // veckorabatt
            return totalPrice;
        }
    }
}