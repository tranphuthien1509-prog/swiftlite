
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

public class TripPaymentRequestedConsumer : BackgroundService
{
    private readonly RabbitMqConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TripPaymentRequestedConsumer> _logger;

    public TripPaymentRequestedConsumer(
        RabbitMqConnection connection,
        IServiceScopeFactory scopeFactory,
        ILogger<TripPaymentRequestedConsumer> logger)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var connection = await _connection.GetConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "swiftlite.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        await channel.QueueDeclareAsync(
            queue: "payment.trip-payment-requested",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "payment.trip-payment-requested",
            exchange: "swiftlite.events",
            routingKey: "ride.payment.requested");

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
                    JsonSerializer.Deserialize<TripPaymentRequestedEvent>(
                        eventArgs.Body.ToArray());

                if (paymentEvent is null ||
                    paymentEvent.TripId == Guid.Empty ||
                    paymentEvent.Amount <= 0 ||
                    string.IsNullOrWhiteSpace(paymentEvent.IdempotencyKey))
                {
                    throw new JsonException(
                        "Invalid trip payment request event.");
                }

                using var scope = _scopeFactory.CreateScope();

                var paymentService =
                    scope.ServiceProvider.GetRequiredService<IPaymentService>();

                var request = new CreatePaymentRequest
                {
                    TripId = paymentEvent.TripId,
                    Amount = paymentEvent.Amount,
                    Currency = paymentEvent.Currency,
                    IdempotencyKey = paymentEvent.IdempotencyKey,
                    PaymentToken = null
                };

                var payment =
                    await paymentService.CreatePaymentAsync(request);

                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);

                _logger.LogInformation(
                    "Trip payment processed. TripId: {TripId}, PaymentId: {PaymentId}, Status: {Status}",
                    paymentEvent.TripId,
                    payment.Id,
                    payment.Status);
            }
            catch (JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Invalid trip payment request event.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(
                    ex,
                    "Trip payment request validation failed.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(
                    ex,
                    "Trip payment request cannot be processed.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error processing trip payment request.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "payment.trip-payment-requested",
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation(
            "TripPaymentRequestedConsumer is listening.");

        try
        {
            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "TripPaymentRequestedConsumer is stopping.");
        }
    }
}
