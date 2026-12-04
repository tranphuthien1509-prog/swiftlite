
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class CancelledState : ITripState
{
    public TripStatus Status => TripStatus.Cancelled;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return false;
    }
}
