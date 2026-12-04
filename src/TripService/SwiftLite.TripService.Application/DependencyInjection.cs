using Microsoft.Extensions.DependencyInjection;
using SwiftLite.TripService.Application.Services;

namespace SwiftLite.TripService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<TripApplicationService>();

        return services;
    }
}