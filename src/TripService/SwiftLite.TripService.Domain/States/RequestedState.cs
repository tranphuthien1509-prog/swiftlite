
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class RequestedState : ITripState
{
    public TripStatus Status => TripStatus.Requested;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.DriverAccepted
            || newStatus == TripStatus.Cancelled
            || newStatus == TripStatus.Failed;
    }
}
