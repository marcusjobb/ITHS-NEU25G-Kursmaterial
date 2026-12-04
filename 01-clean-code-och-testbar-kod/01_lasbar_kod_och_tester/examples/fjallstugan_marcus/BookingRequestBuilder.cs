namespace Fjallstugan;

public class BookingRequestBuilder
{
    private string _name = string.Empty;
    private DateTime _startDay;
    private int _daysStaying;
    private RoomType _roomType;
    private bool _discount;
    private bool _hasChildren;
    public BookingRequestBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public BookingRequestBuilder WithStartDay(DateTime startDay)
    {
        _startDay = startDay;
        return this;
    }

    public BookingRequestBuilder WithStartDay(string startDay)
    {
        _startDay = DateTime.Parse(startDay);
        return this;
    }


    public BookingRequestBuilder WithDaysStaying(int daysStaying)
    {
        _daysStaying = daysStaying;
        return this;
    }

    public BookingRequestBuilder WithRoomType(RoomType roomType)
    {
        _roomType = roomType;
        return this;
    }

    public BookingRequestBuilder WithRoomType(int roomType)
    {
        _roomType = (RoomType)roomType;
        return this;
    }

    public BookingRequestBuilder WithDiscount(bool discount)
    {
        _discount = discount;
        return this;
    }

    public BookingRequestBuilder WithChildren(bool children)
    {
        _hasChildren = children;
        return this;
    }

    public BookingRequest Build() =>
        new(_name, _startDay, _daysStaying, _roomType, _discount, _hasChildren);
}
