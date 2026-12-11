using SwiftLite.Payment.Application.Contracts;
using SwiftLite.Payment.Application.Interfaces;

namespace SwiftLite.Payment.Infrastructure.Messaging;

public class RabbitMqPaymentEventPublisher : IPaymentEventPublisher
{
    private readonly PaymentEventPublisher _publisher;

    public RabbitMqPaymentEventPublisher(
        PaymentEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task PublishPaymentSucceededAsync(
        PaymentSucceededEvent paymentEvent)
    {
        await _publisher.PublishAsync(
            exchange: "swiftlite.events",
            routingKey: "payment.succeeded",
            message: paymentEvent
        );
    }
}