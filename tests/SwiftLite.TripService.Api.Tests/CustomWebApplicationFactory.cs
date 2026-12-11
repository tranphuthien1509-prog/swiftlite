
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Infrastructure.Messaging;
using SwiftLite.TripService.Infrastructure.Persistence;

namespace SwiftLite.TripService.Api.Tests;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            // Remove the real database configuration
            services.RemoveAll<TripDbContext>();
            services.RemoveAll<DbContextOptions<TripDbContext>>();

            // Configure test database
            services.AddDbContext<TripDbContext>(options =>
                options.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;" +
                    "Database=SwiftLite_TripDb_Test;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;"
                )
            );

            // Replace real Pricing Service with fake implementation
            services.RemoveAll<ITripPricingService>();
            services.AddSingleton<
                ITripPricingService,
                FakeTripPricingService>();

            // Replace real Matching Service with fake implementation
            services.RemoveAll<IMatchingService>();
            services.AddSingleton<
                IMatchingService,
                FakeMatchingService>();

            // Disable RabbitMQ consumer during API tests
            var rabbitConsumer = services.FirstOrDefault(
                descriptor =>
                    descriptor.ServiceType == typeof(IHostedService) &&
                    descriptor.ImplementationType ==
                    typeof(PaymentSucceededConsumer));

            if (rabbitConsumer != null)
            {
                services.Remove(rabbitConsumer);
            }
        });
    }
}

public class FakeTripPricingService : ITripPricingService
{
    public Task<decimal> CalculateQuoteAsync(
        double distanceKm,
        double estimatedTimeMinutes)
    {
        return Task.FromResult(150000m);
    }
}

public class FakeMatchingService : IMatchingService
{
    public Task<IReadOnlyList<MatchingDriverDto>> FindNearestDriversAsync(
        double latitude,
        double longitude,
        int limit)
    {
        IReadOnlyList<MatchingDriverDto> drivers =
        [
            new MatchingDriverDto
            {
                Id = "test-driver-001",
                FullName = "Test Driver"
            }
        ];

        return Task.FromResult(drivers);
    }

    public Task<bool> TryReserveDriverAsync(string driverId)
    {
        return Task.FromResult(true);
    }

    public Task<bool> ReleaseDriverAsync(string driverId)
    {
        return Task.FromResult(true);
    }
}
