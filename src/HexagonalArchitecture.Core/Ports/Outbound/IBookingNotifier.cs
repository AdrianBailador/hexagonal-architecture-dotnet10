using HexagonalArchitecture.Core.Domain;

namespace HexagonalArchitecture.Core.Ports.Outbound;

public interface IBookingNotifier
{
    Task NotifyBookingConfirmedAsync(Booking booking, CancellationToken ct = default);
}
