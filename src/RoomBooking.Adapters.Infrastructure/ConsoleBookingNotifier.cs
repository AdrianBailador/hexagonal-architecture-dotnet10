using Microsoft.Extensions.Logging;
using RoomBooking.Core.Domain;
using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Adapters.Infrastructure;

public sealed class ConsoleBookingNotifier(ILogger<ConsoleBookingNotifier> logger) : IBookingNotifier
{
    public Task NotifyBookingConfirmedAsync(Booking booking, CancellationToken ct = default)
    {
        logger.LogInformation(
            "Booking {BookingId} confirmed for room {RoomId}: {Start:O} to {End:O}.",
            booking.Id, booking.RoomId, booking.Range.Start, booking.Range.End);

        return Task.CompletedTask;
    }
}
