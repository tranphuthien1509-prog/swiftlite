
using SwiftLite.TripService.Domain.Enums;
using SwiftLite.TripService.Domain.States;

namespace SwiftLite.TripService.Domain.Entities;

public class Trip
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string PickupAddress { get; private set; }

    public string DestinationAddress { get; private set; }

    public TripStatus Status { get; private set; } = TripStatus.Requested;
    public int DriverRejectionCount { get; private set; } = 0;
    public bool IsPriceAccepted { get; private set; } = false;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Trip(string pickupAddress, string destinationAddress)
    {
        if (string.IsNullOrWhiteSpace(pickupAddress))
            throw new ArgumentException("Pickup address is required.");

        if (string.IsNullOrWhiteSpace(destinationAddress))
            throw new ArgumentException("Destination address is required.");

        PickupAddress = pickupAddress.Trim();
        DestinationAddress = destinationAddress.Trim();
    }

    public void UpdateStatus(TripStatus newStatus)
    {
        if (newStatus == TripStatus.DriverAccepted && !IsPriceAccepted)
        {
            throw new InvalidOperationException(
                "Rider must accept the price before a driver can accept the trip."
            );
        }
        ITripState currentState = TripStateFactory.Create(Status);

        if (!currentState.CanTransitionTo(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change trip status from {Status} to {newStatus}."
            );
        }

        Status = newStatus;
    }

    public void AcceptPrice()
    {
        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Price can only be accepted when the trip is Requested."
            );
        }

        IsPriceAccepted = true;
    }

    public void RejectPrice()
    {
        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Price can only be rejected when the trip is Requested."
            );
        }

        if (IsPriceAccepted)
        {
            throw new InvalidOperationException(
                "Price has already been accepted."
            );
        }

        UpdateStatus(TripStatus.Cancelled);
    }

    public void RegisterDriverRejection(int maxRejections)
    {
        if (maxRejections < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxRejections),
                "Maximum rejections cannot be negative."
            );
        }

        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Driver rejection can only be recorded when the trip is Requested."
            );
        }
        if (!IsPriceAccepted)
        {
            throw new InvalidOperationException(
                "Rider must accept the price before driver matching."
            );
        }

        DriverRejectionCount++;

        if (DriverRejectionCount > maxRejections)
        {
            UpdateStatus(TripStatus.Failed);
        }
    }

}
