namespace RoomBooking.Core.Ports.Outbound;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
