namespace Fjallstugan;

public class BookingReceipt
{
    public decimal BasePrice { get; set; }
    public decimal ChildDiscount { get; set; }
    public decimal ChristmasSurcharge { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int DaysStaying { get; set; }
    public decimal MemberDiscount { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal WeekDiscount { get; set; }

    public override string ToString()
    {
        return $"Kund: {CustomerName}\n"
            + $"Rum: {RoomName}\n"
            + $"Incheckning: {StartDate:yyyy-MM-dd}\n"
            + $"Antal nätter: {DaysStaying}\n"
            + $"Grundpris: {BasePrice:0.00}\n"
            + $"Jultillägg: Du sparade {-ChristmasSurcharge:0.00} kr\n"
            + $"Veckorabatt: Du sparade {WeekDiscount:0.00} kr\n"
            + $"Stammisrabatt: Du sparade {MemberDiscount:0.00} kr\n"
            + $"Barnrabatt: Du sparade {ChildDiscount:0.00} kr\n"
            + $"Att betala: {TotalPrice:0.00}";
    }
}
