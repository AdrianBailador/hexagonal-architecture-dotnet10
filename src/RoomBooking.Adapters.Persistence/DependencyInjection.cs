using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Adapters.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceAdapter(this IServiceCollection services)
    {
        services.AddDbContext<BookingDbContext>(options =>
            options.UseInMemoryDatabase("room-booking"));

        services.AddScoped<IBookingRepository, EfBookingRepository>();

        return services;
    }
}
