using Microsoft.EntityFrameworkCore;
using HexagonalArchitecture.Core.Domain;

namespace HexagonalArchitecture.Adapters.Persistence;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
    }
}
