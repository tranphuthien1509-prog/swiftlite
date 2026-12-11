
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SwiftLite.TripService.Application.Services;

namespace SwiftLite.TripService.Infrastructure.Messaging;

public class PaymentSucceededConsumer : BackgroundService
{
    private readonly RabbitMqConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PaymentSucceededConsumer> _logger;

    public PaymentSucceededConsumer(
        RabbitMqConnection connection,
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentSucceededConsumer> logger)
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
            queue: "trip.payment-succeeded",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "trip.payment-succeeded",
            exchange: "swiftlite.events",
            routingKey: "payment.succeeded");

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var paymentEvent =
                    JsonSerializer.Deserialize<PaymentSucceededEvent>(
                        eventArgs.Body.ToArray());

                if (paymentEvent is null ||
                    paymentEvent.PaymentId == Guid.Empty ||
                    paymentEvent.TripId == Guid.Empty ||
                    paymentEvent.Amount <= 0)
                {
                    throw new JsonException("Invalid payment event.");
                }

                using var scope = _scopeFactory.CreateScope();

                var tripService =
                    scope.ServiceProvider.GetRequiredService<TripApplicationService>();

                var trip = await tripService.MarkPaymentSucceededAsync(
                    paymentEvent.TripId);

                if (trip is null)
                {
                    await PublishRefundRequestAsync(
                        channel, paymentEvent,
                        "Trip not found during payment completion.");

                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag, false);

                    return;
                }

                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag, false);

                _logger.LogInformation(
                    "Trip {TripId} marked as Paid.",
                    paymentEvent.TripId);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid payment event.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (InvalidOperationException ex)
            {
                try
                {
                    var paymentEvent =
                        JsonSerializer.Deserialize<PaymentSucceededEvent>(
                            eventArgs.Body.ToArray());

                    if (paymentEvent is null)
                        throw new JsonException("Invalid payment event.");

                    await PublishRefundRequestAsync(
                        channel,
                        paymentEvent,
                        $"Saga compensation: {ex.Message}");

                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        multiple: false);

                    _logger.LogWarning(
                        "Trip completion failed. Refund requested for Payment {PaymentId}.",
                        paymentEvent.PaymentId);
                }
                catch (Exception compensationException)
                {
                    _logger.LogError(
                        compensationException,
                        "Failed to publish compensation request.");

                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Payment event processing failed.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "trip.payment-succeeded",
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation(
            "PaymentSucceededConsumer is listening.");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "PaymentSucceededConsumer is stopping.");
        }
    }

    private static async Task PublishRefundRequestAsync(
        IChannel channel,
        PaymentSucceededEvent paymentEvent,
        string reason)
    {
        var refundEvent = new PaymentRefundRequestedEvent
        {
            PaymentId = paymentEvent.PaymentId,
            TripId = paymentEvent.TripId,
            Amount = paymentEvent.Amount,
            Reason = reason,
            IdempotencyKey =
                $"saga-compensation-{paymentEvent.PaymentId:N}"
        };

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(refundEvent));

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: "swiftlite.events",
            routingKey: "payment.refund.requested",
            mandatory: true,
            basicProperties: properties,
            body: body);
    }
}
