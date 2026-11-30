using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Adapters.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
