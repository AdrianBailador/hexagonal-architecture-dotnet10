namespace HexagonalArchitecture.Core.Domain;

public sealed class BookingInPastException : Exception
{
    public Guid RoomId { get; }
    public TimeRange Range { get; }

    public BookingInPastException(Guid roomId, TimeRange range)
        : base($"Cannot book room {roomId} starting at {range.Start:O} because it is in the past.")
    {
        RoomId = roomId;
        Range = range;
    }
}
