using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;

namespace SwiftLite.TripService.Infrastructure.Messaging;

public class RabbitMqTripPaymentEventPublisher
    : ITripPaymentEventPublisher
{
    private readonly RabbitMqConnection _connection;

    public RabbitMqTripPaymentEventPublisher(
        RabbitMqConnection connection)
    {
        _connection = connection;
    }

    public async Task PublishPaymentRequestedAsync(
        TripPaymentRequestedEvent paymentEvent)
    {
        ArgumentNullException.ThrowIfNull(paymentEvent);

        var connection = await _connection.GetConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "swiftlite.events",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(paymentEvent));

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: "swiftlite.events",
            routingKey: "ride.payment.requested",
            mandatory: true,
            basicProperties: properties,
            body: body);
    }
}