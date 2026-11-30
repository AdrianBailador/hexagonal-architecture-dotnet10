using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HexagonalArchitecture.Core.Domain;

namespace HexagonalArchitecture.Adapters.Persistence;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.RoomId).IsRequired();
        builder.Property(b => b.BookedBy).IsRequired();

        builder.OwnsOne(b => b.Range, range =>
        {
            range.Property(r => r.Start).IsRequired();
            range.Property(r => r.End).IsRequired();
        });
    }
}
