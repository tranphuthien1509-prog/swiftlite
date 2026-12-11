
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SwiftLite.Payment.Application.Contracts;
using SwiftLite.Payment.Application.DTOs;
using SwiftLite.Payment.Application.Interfaces;

namespace SwiftLite.Payment.Infrastructure.Messaging;

public class RefundRequestedConsumer : BackgroundService
{
    private readonly RabbitMqConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RefundRequestedConsumer> _logger;

    public RefundRequestedConsumer(
        RabbitMqConnection connection,
        IServiceScopeFactory scopeFactory,
        ILogger<RefundRequestedConsumer> logger)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var connection = await _connection.GetConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "swiftlite.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        await channel.QueueDeclareAsync(
            queue: "payment.refund-requested",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "payment.refund-requested",
            exchange: "swiftlite.events",
            routingKey: "payment.refund.requested");

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var refundEvent =
                    JsonSerializer.Deserialize<PaymentRefundRequestedEvent>(
                        eventArgs.Body.ToArray());

                if (refundEvent is null ||
                    refundEvent.PaymentId == Guid.Empty ||
                    refundEvent.Amount <= 0 ||
                    string.IsNullOrWhiteSpace(refundEvent.IdempotencyKey))
                {
                    throw new JsonException("Invalid refund request event.");
                }

                using var scope = _scopeFactory.CreateScope();

                var paymentService =
                    scope.ServiceProvider.GetRequiredService<IPaymentService>();

                var request = new CreateRefundRequest
                {
                    Amount = refundEvent.Amount,
                    Reason = string.IsNullOrWhiteSpace(refundEvent.Reason)
                        ? "Saga compensation"
                        : refundEvent.Reason,
                    IdempotencyKey = refundEvent.IdempotencyKey
                };

                var refund = await paymentService.CreateRefundAsync(
                    refundEvent.PaymentId,
                    request);

                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);

                _logger.LogInformation(
                    "Saga compensation processed. PaymentId: {PaymentId}, RefundId: {RefundId}, Status: {Status}",
                    refundEvent.PaymentId,
                    refund.Id,
                    refund.Status);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid refund request event.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Refund request validation failed.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Refund request cannot be processed.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing refund request.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "payment.refund-requested",
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation(
            "RefundRequestedConsumer is listening.");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "RefundRequestedConsumer is stopping.");
        }
    }
}
