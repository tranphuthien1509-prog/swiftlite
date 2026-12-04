using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Infrastructure.Persistence;
using SwiftLite.TripService.Infrastructure.Repositories;

namespace SwiftLite.TripService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TripDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            ));

        services.AddScoped<ITripRepository, TripRepository>();

        return services;
    }
}