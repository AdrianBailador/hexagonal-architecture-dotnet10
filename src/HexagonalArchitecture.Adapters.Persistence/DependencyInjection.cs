using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Adapters.Persistence;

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
