using SwiftLite.TripService.Application.DTOs;

namespace SwiftLite.TripService.Application.Interfaces;

public interface ITripPaymentEventPublisher
{
    Task PublishPaymentRequestedAsync(
        TripPaymentRequestedEvent paymentEvent);
}