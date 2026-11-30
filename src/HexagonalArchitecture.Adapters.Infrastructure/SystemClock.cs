using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Adapters.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
