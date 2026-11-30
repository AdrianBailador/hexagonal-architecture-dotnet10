using HexagonalArchitecture.Core.Domain;
using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Core.Tests.Fakes;

public sealed class FakeBookingNotifier : IBookingNotifier
{
    private readonly List<Booking> _notified = [];

    public IReadOnlyList<Booking> Notified => _notified;

    public Task NotifyBookingConfirmedAsync(Booking booking, CancellationToken ct = default)
    {
        _notified.Add(booking);
        return Task.CompletedTask;
    }
}
