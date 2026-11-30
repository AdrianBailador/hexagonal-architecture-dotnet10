using Microsoft.Extensions.DependencyInjection;
using HexagonalArchitecture.Core.Ports.Outbound;

namespace HexagonalArchitecture.Adapters.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureAdapters(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IBookingNotifier, ConsoleBookingNotifier>();

        return services;
    }
}
