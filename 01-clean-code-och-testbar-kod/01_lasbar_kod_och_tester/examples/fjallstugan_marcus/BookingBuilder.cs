namespace Fjallstugan;

public class BookingBuilder
{
    private string _name = string.Empty;
    private DateOnly _date;
    private int _daysStaying;
    private decimal _totalPrice;

    public BookingBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public BookingBuilder WithDate(DateTime date)
    {
        _date = DateOnly.FromDateTime(date);
        return this;
    }

    public BookingBuilder WithDaysStaying(int daysStaying)
    {
        _daysStaying = daysStaying;
        return this;
    }

    public BookingBuilder WithTotalPrice(decimal totalPrice)
    {
        _totalPrice = totalPrice;
        return this;
    }

    public Booking Build() => new Booking()
    {
        Name = _name,
        Date = _date,
        DaysStaying = _daysStaying,
        totalPrice = _totalPrice,
    };
}
