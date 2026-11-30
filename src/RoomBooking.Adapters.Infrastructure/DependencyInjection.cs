using Microsoft.Extensions.DependencyInjection;
using RoomBooking.Core.Ports.Outbound;

namespace RoomBooking.Adapters.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureAdapters(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IBookingNotifier, ConsoleBookingNotifier>();

        return services;
    }
}
