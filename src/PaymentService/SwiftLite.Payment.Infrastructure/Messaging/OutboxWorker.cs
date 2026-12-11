
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SwiftLite.Payment.Application.Contracts;
using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Infrastructure.Persistence.Repositories;

namespace SwiftLite.Payment.Infrastructure.Messaging;

public class OutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var repository = scope.ServiceProvider
                    .GetRequiredService<OutboxRepository>();

                var publisher = scope.ServiceProvider
                    .GetRequiredService<IPaymentEventPublisher>();

                var messages =
                    await repository.GetPendingMessagesAsync();

                foreach (var message in messages)
                {
                    try
                    {
                        if (message.Type != "payment.succeeded")
                        {
                            throw new InvalidOperationException(
                                $"Unsupported event type: {message.Type}");
                        }

                        var paymentEvent =
                            JsonSerializer.Deserialize<PaymentSucceededEvent>(
                                message.Content);

                        if (paymentEvent is null)
                        {
                            throw new InvalidOperationException(
                                "Cannot deserialize payment event.");
                        }

                        await publisher.PublishPaymentSucceededAsync(
                            paymentEvent);

                        message.ProcessedAt = DateTime.UtcNow;
                        message.Error = null;

                        await repository.UpdateAsync(message);

                        _logger.LogInformation(
                            "Published Outbox message {MessageId}",
                            message.Id);
                    }
                    catch (Exception ex)
                    {
                        message.Error = ex.Message;

                        await repository.UpdateAsync(message);

                        _logger.LogError(
                            ex,
                            "Failed to publish Outbox message {MessageId}",
                            message.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while processing Outbox messages");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(5),
                stoppingToken);
        }
    }
}
