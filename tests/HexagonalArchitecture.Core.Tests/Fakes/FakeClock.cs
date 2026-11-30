using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Core.Tests.Fakes;

public sealed class FakeClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; } = utcNow;
}
