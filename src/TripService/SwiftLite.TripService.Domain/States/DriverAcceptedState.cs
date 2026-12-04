
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class DriverAcceptedState : ITripState
{
    public TripStatus Status => TripStatus.DriverAccepted;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.EnRoute;
    }
}
