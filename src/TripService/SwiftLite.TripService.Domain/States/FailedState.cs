
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class FailedState : ITripState
{
    public TripStatus Status => TripStatus.Failed;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return false;
    }
}
