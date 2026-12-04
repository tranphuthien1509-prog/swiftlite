
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public class PickedUpState : ITripState
{
    public TripStatus Status => TripStatus.PickedUp;

    public bool CanTransitionTo(TripStatus newStatus)
    {
        return newStatus == TripStatus.DroppedOff;
    }
}
