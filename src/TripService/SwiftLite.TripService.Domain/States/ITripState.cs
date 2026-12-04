
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public interface ITripState
{
    TripStatus Status { get; }

    bool CanTransitionTo(TripStatus newStatus);
}
