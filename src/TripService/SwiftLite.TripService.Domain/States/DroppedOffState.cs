
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class DroppedOffState : ITripState
{
    public TripStatus Status => TripStatus.DroppedOff;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.PaymentPending;
    }
}
