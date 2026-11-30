namespace HexagonalArchitecture.Core.Domain;

public sealed class DoubleBookingException : Exception
{
    public Guid RoomId { get; }
    public TimeRange Range { get; }

    public DoubleBookingException(Guid roomId, TimeRange range)
        : base($"Room {roomId} already has a booking overlapping {range.Start:O}-{range.End:O}.")
    {
        RoomId = roomId;
        Range = range;
    }
}
