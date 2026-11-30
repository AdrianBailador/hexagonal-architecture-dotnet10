namespace HexagonalArchitecture.Core.Domain;

public sealed class Booking
{
    public Guid Id { get; private set; }
    public Guid RoomId { get; private set; }
    public TimeRange Range { get; private set; } = null!;
    public string BookedBy { get; private set; } = string.Empty;

    private Booking()
    {
    }

    private Booking(Guid id, Guid roomId, TimeRange range, string bookedBy)
    {
        Id = id;
        RoomId = roomId;
        Range = range;
        BookedBy = bookedBy;
    }

    public static Booking Create(
        Guid roomId,
        TimeRange range,
        string bookedBy,
        DateTimeOffset now,
        IEnumerable<Booking> existingBookingsForRoom)
    {
        if (range.Start < now)
        {
            throw new BookingInPastException(roomId, range);
        }

        if (existingBookingsForRoom.Any(b => b.Range.OverlapsWith(range)))
        {
            throw new DoubleBookingException(roomId, range);
        }

        return new Booking(Guid.NewGuid(), roomId, range, bookedBy);
    }
}
