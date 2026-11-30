using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Core.Tests.Fakes;

public sealed class FakeClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; } = utcNow;
}
