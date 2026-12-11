
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Infrastructure.Messaging;
using SwiftLite.TripService.Infrastructure.Persistence;
using SwiftLite.TripService.Infrastructure.Repositories;
using SwiftLite.TripService.Infrastructure.Services;

namespace SwiftLite.TripService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // SQL Server
        services.AddDbContext<TripDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Repository
        services.AddScoped<ITripRepository, TripRepository>();

        // Outbox Service
        services.AddScoped<IOutboxService, OutboxService>();

        // Matching Service via API Gateway
        services.AddHttpClient("MatchingClient", client =>
        {
            client.BaseAddress = new Uri(
                configuration["Services:ApiGatewayUrl"] ?? "http://localhost:5114/");

            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<IMatchingService, MatchingHttpClient>();

        // Pricing Service via API Gateway
        services.AddHttpClient("PricingClient", client =>
        {
            client.BaseAddress = new Uri(
                configuration["Services:ApiGatewayUrl"] ?? "http://localhost:5114/");

            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<ITripPricingService, TripPricingHttpClient>();

        // RabbitMQ
        services.Configure<RabbitMqSettings>(options =>
        {
            options.HostName = configuration["RabbitMQ:HostName"] ?? "localhost";
            options.Port = int.TryParse(
                configuration["RabbitMQ:Port"], out var port)
                ? port
                : 5672;

            options.UserName = configuration["RabbitMQ:UserName"] ?? "guest";
            options.Password = configuration["RabbitMQ:Password"] ?? "guest";
        });

        services.AddSingleton<RabbitMqConnection>();

        // Payment event publisher
        services.AddSingleton<
            ITripPaymentEventPublisher,
            RabbitMqTripPaymentEventPublisher>();

        // Payment event consumer
        services.AddHostedService<PaymentSucceededConsumer>();
        services.AddHostedService<TripOutboxWorker>();
        return services;
    }
}
