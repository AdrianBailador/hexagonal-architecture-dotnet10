using HexagonalArchitecture.Core.Domain;
using Xunit;

namespace HexagonalArchitecture.Core.Tests;

public class BookingTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Nine = Now.AddHours(1);
    private static readonly DateTimeOffset Ten = Now.AddHours(2);

    [Fact]
    public void Create_succeeds_when_room_is_free()
    {
        var roomId = Guid.NewGuid();
        var range = new TimeRange(Nine, Ten);

        var booking = Booking.Create(roomId, range, "alice@example.com", Now, existingBookingsForRoom: []);

        Assert.Equal(roomId, booking.RoomId);
        Assert.Equal(range, booking.Range);
    }

    [Fact]
    public void Create_throws_when_range_overlaps_an_existing_booking()
    {
        var roomId = Guid.NewGuid();
        var existing = Booking.Create(roomId, new TimeRange(Nine, Ten), "alice@example.com", Now, []);

        var overlapping = new TimeRange(Nine.AddMinutes(30), Ten.AddMinutes(30));

        Assert.Throws<DoubleBookingException>(() =>
            Booking.Create(roomId, overlapping, "bob@example.com", Now, [existing]));
    }

    [Fact]
    public void Create_allows_back_to_back_bookings()
    {
        var roomId = Guid.NewGuid();
        var existing = Booking.Create(roomId, new TimeRange(Nine, Ten), "alice@example.com", Now, []);

        var nextHour = new TimeRange(Ten, Ten.AddHours(1));

        var booking = Booking.Create(roomId, nextHour, "bob@example.com", Now, [existing]);

        Assert.Equal(nextHour, booking.Range);
    }

    [Fact]
    public void Create_throws_when_range_starts_in_the_past()
    {
        var roomId = Guid.NewGuid();
        var pastRange = new TimeRange(Now.AddHours(-2), Now.AddHours(-1));

        Assert.Throws<BookingInPastException>(() =>
            Booking.Create(roomId, pastRange, "alice@example.com", Now, []));
    }
}
