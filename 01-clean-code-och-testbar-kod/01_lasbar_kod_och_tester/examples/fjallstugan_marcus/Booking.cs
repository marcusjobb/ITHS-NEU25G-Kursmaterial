namespace Fjallstugan;
public class Booking
{
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int DaysStaying { get; set; }
    public decimal totalPrice { get; set; }
}
