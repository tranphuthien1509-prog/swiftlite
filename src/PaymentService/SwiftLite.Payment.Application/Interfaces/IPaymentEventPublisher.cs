using SwiftLite.Payment.Application.Contracts;

namespace SwiftLite.Payment.Application.Interfaces;

public interface IPaymentEventPublisher
{
    Task PublishPaymentSucceededAsync(
        PaymentSucceededEvent paymentEvent);
}