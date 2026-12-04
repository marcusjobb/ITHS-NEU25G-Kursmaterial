namespace BookingTests
{
    using Fjallstugan;

    public class BookingCharacterizationTests
    {
        [Theory]
        [InlineData("2026-12-07", 2, 1, false, 1790.00)]   // mån–tis, standardrum
        [InlineData("2026-12-11", 2, 1, false, 2237.50)]   // fre–lör, helgtillägg
        [InlineData("2026-12-07", 7, 2, false, 8741.25)]   // en vecka, veckorabatt
        [InlineData("2026-12-07", 7, 2, true, 8591.25)]    // vecka + stammis
        [InlineData("2026-12-07", 0, 1, true, 00)]    // 0 nätter, stammis!
        [InlineData("2026-12-07", 0, 1, false, 00)]    // 0 nätter, stammis!
        public void Boka_ReturnsSamePriceAsBefore(string checkIn, int nights,
            int roomType, bool isRegular, double expected)
        {
            var handler = new BookingHandler();

            var book = new BookingRequestBuilder()
                .WithName("Test")
                .WithStartDay(checkIn) // Farligt om datumet är britttisk/amerikansk. "03/04/2025" → 4 mars på en-US, men 3 april på en-GB
                .WithDaysStaying(nights)
                .WithRoomType(roomType)
                .WithDiscount(isRegular)
                .WithChildren(false)
                .Build();

            var price = handler.Book(book);
            Assert.Equal((decimal)expected, price,2); // <--- ,2 = deltavärde som avrundar automagiskt
        }
    }
}
