
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class PaidState : ITripState
{
    public TripStatus Status => TripStatus.Paid;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return false;
    }
}
