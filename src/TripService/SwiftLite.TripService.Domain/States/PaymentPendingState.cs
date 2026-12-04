
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class PaymentPendingState : ITripState
{
    public TripStatus Status => TripStatus.PaymentPending;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.Paid
            || newStatus == TripStatus.Failed;
    }
}
