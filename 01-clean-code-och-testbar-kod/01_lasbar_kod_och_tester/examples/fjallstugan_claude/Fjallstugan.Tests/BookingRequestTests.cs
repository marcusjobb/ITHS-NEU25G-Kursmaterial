namespace Fjallstugan.Tests;

public class BookingRequestTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);

    [Theory]
    [InlineData(0)]    // Pelles kod gav −150 kr för en stammis
    [InlineData(-3)]   // Pelles kod gav 0 kr, eller −150 kr för en stammis
    public void Create_WithoutNights_IsRejected(int nights)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BookingRequest("Test", Monday, nights, RoomType.Standard));
    }

    [Fact]
    public void Create_WithUnknownRoomType_IsRejected()
    {
        // Pelles kod gav rumstyp 4 gratis
        Assert.Throws<ArgumentOutOfRangeException>(() => new BookingRequest("Test", Monday, 2, (RoomType)4));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutName_IsRejected(string name)
    {
        Assert.Throws<ArgumentException>(() => new BookingRequest(name, Monday, 2, RoomType.Standard));
    }

    [Fact]
    public void EachNight_ListsEveryNightFromCheckIn()
    {
        var request = new BookingRequest("Test", Monday, 3, RoomType.Standard);

        Assert.Equal([Monday, Monday.AddDays(1), Monday.AddDays(2)], request.EachNight());
    }
}
