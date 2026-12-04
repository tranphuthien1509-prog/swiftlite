
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.States;

public static class TripStateFactory
{
    public static ITripState Create(TripStatus status)
    {
        return status switch
        {
            TripStatus.Requested =>
                new RequestedState(),

            TripStatus.DriverAccepted =>
                new DriverAcceptedState(),

            TripStatus.EnRoute =>
                new EnRouteState(),

            TripStatus.PickedUp =>
                new PickedUpState(),

            TripStatus.DroppedOff =>
                new DroppedOffState(),

            TripStatus.PaymentPending =>
                new PaymentPendingState(),

            TripStatus.Paid =>
                new PaidState(),

            TripStatus.Cancelled =>
                new CancelledState(),

            TripStatus.Failed =>
                new FailedState(),

            _ => throw new ArgumentOutOfRangeException(
                nameof(status),
                status,
                "Unknown trip status."
            )
        };
    }
}
