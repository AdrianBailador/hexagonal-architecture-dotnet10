using HexagonalArchitecture.Core.Domain;
using HexagonalArchitecture.Core.Ports.Inbound;
using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Core.UseCases;

public sealed class BookRoomInteractor(
    IBookingRepository repository,
    IClock clock,
    IBookingNotifier notifier) : IBookRoomUseCase
{
    public async Task<BookRoomResult> HandleAsync(BookRoomRequest request, CancellationToken ct = default)
    {
        var range = new TimeRange(request.Start, request.End);
        var existingBookings = await repository.GetByRoomIdAsync(request.RoomId, ct);

        var booking = Booking.Create(request.RoomId, range, request.BookedBy, clock.UtcNow, existingBookings);

        await repository.AddAsync(booking, ct);
        await notifier.NotifyBookingConfirmedAsync(booking, ct);

        return new BookRoomResult(booking.Id);
    }
}
