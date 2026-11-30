using RoomBooking.Core.Domain;

namespace RoomBooking.Core.Ports.Outbound;

public interface IBookingRepository
{
    Task<IReadOnlyList<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default);

    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(Booking booking, CancellationToken ct = default);
}
