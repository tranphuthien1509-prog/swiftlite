
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class EnRouteState : ITripState
{
    public TripStatus Status => TripStatus.EnRoute;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.PickedUp;
    }
}
