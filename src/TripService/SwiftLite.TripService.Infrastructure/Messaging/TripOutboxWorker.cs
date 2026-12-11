
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Infrastructure.Persistence;

namespace SwiftLite.TripService.Infrastructure.Messaging;

public class TripOutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TripOutboxWorker> _logger;

    public TripOutboxWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<TripOutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Trip Outbox Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while processing Trip Outbox messages.");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(5),
                stoppingToken);
        }

        _logger.LogInformation("Trip Outbox Worker stopped.");
    }

    private async Task ProcessPendingMessagesAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var dbContext =
            scope.ServiceProvider.GetRequiredService<TripDbContext>();

        var publisher =
            scope.ServiceProvider.GetRequiredService<ITripPaymentEventPublisher>();

        var messages = await dbContext.OutboxMessages
            .Where(x =>
                x.ProcessedAt == null &&
                x.Type == "ride.payment.requested")
            .OrderBy(x => x.OccurredAt)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var paymentEvent =
                    JsonSerializer.Deserialize<TripPaymentRequestedEvent>(
                        message.Content);

                if (paymentEvent == null)
                {
                    throw new InvalidOperationException(
                        "Cannot deserialize TripPaymentRequestedEvent.");
                }

                await publisher.PublishPaymentRequestedAsync(paymentEvent);

                message.ProcessedAt = DateTime.UtcNow;
                message.Error = null;

                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Published payment event for TripId {TripId}",
                    paymentEvent.TripId);
            }
            catch (Exception ex)
            {
                message.Error = ex.Message;

                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogError(
                    ex,
                    "Failed to publish Outbox message {MessageId}",
                    message.Id);
            }
        }
    }
}
