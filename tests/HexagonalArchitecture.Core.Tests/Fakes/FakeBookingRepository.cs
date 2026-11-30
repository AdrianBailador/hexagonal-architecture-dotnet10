using HexagonalArchitecture.Core.Domain;
using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Core.Tests.Fakes;

public sealed class FakeBookingRepository : IBookingRepository
{
    private readonly List<Booking> _bookings = [];

    public IReadOnlyList<Booking> Added => _bookings;

    public Task<IReadOnlyList<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Booking>>(_bookings.Where(b => b.RoomId == roomId).ToList());

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_bookings.FirstOrDefault(b => b.Id == id));

    public Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        _bookings.Add(booking);
        return Task.CompletedTask;
    }
}
