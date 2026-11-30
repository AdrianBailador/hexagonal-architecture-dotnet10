using Microsoft.EntityFrameworkCore;
using RoomBooking.Core.Domain;
using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Adapters.Persistence;

public sealed class EfBookingRepository(BookingDbContext context) : IBookingRepository
{
    public async Task<IReadOnlyList<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default) =>
        await context.Bookings.Where(b => b.RoomId == roomId).ToListAsync(ct);

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        context.Bookings.Add(booking);
        await context.SaveChangesAsync(ct);
    }
}
