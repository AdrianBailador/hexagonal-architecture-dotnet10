using RoomBooking.Core.Domain;

namespace RoomBooking.Core.Ports.Outbound;

public interface IBookingNotifier
{
    Task NotifyBookingConfirmedAsync(Booking booking, CancellationToken ct = default);
}
