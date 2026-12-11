using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace SwiftLite.Payment.Infrastructure.Messaging;

public class PaymentEventPublisher
{
    private readonly RabbitMqConnection _connection;

    public PaymentEventPublisher(RabbitMqConnection connection)
    {
        _connection = connection;
    }

    public async Task PublishAsync<T>(
        string exchange,
        string routingKey,
        T message)
    {
        var connection = await _connection.GetConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: exchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        );

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(message)
        );

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: properties,
            body: body
        );
    }
}