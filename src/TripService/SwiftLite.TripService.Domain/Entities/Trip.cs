
using SwiftLite.TripService.Domain.Enums;
using SwiftLite.TripService.Domain.States;

namespace SwiftLite.TripService.Domain.Entities;

public class Trip
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string PickupAddress { get; private set; }

    public string DestinationAddress { get; private set; }

    public double PickupLatitude { get; private set; }

    public double PickupLongitude { get; private set; }

    public double DestinationLatitude { get; private set; }

    public double DestinationLongitude { get; private set; }

    public double EstimatedDistanceKm { get; private set; }

    public double EstimatedTimeMinutes { get; private set; }

    public decimal EstimatedFare { get; private set; }

    public string? DriverId { get; private set; }

    public string? DriverName { get; private set; }

    public TripStatus Status { get; private set; } = TripStatus.Requested;

    public int DriverRejectionCount { get; private set; } = 0;
    public string RejectedDriverIdsJson { get; private set; } = "[]";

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

    public Trip(
        string pickupAddress,
        string destinationAddress,
        double pickupLatitude,
        double pickupLongitude)
        : this(pickupAddress, destinationAddress)
    {
        if (pickupLatitude < -90 || pickupLatitude > 90)
            throw new ArgumentOutOfRangeException(nameof(pickupLatitude));

        if (pickupLongitude < -180 || pickupLongitude > 180)
            throw new ArgumentOutOfRangeException(nameof(pickupLongitude));

        PickupLatitude = pickupLatitude;
        PickupLongitude = pickupLongitude;
    }

    public Trip(
        string pickupAddress,
        string destinationAddress,
        double pickupLatitude,
        double pickupLongitude,
        double destinationLatitude,
        double destinationLongitude)
        : this(
            pickupAddress,
            destinationAddress,
            pickupLatitude,
            pickupLongitude)
    {
        if (destinationLatitude < -90 || destinationLatitude > 90)
            throw new ArgumentOutOfRangeException(nameof(destinationLatitude));

        if (destinationLongitude < -180 || destinationLongitude > 180)
            throw new ArgumentOutOfRangeException(nameof(destinationLongitude));

        DestinationLatitude = destinationLatitude;
        DestinationLongitude = destinationLongitude;
    }

    // Assign driver to trip
    public void AssignDriver(string driverId, string driverName)
    {
        if (Status != TripStatus.Requested)
            throw new InvalidOperationException(
                "Driver can only be assigned when the trip is Requested.");

        if (!IsPriceAccepted)
            throw new InvalidOperationException(
                "Rider must accept the price before driver assignment.");

        if (string.IsNullOrWhiteSpace(driverId))
            throw new ArgumentException("Driver ID is required.");

        if (string.IsNullOrWhiteSpace(driverName))
            throw new ArgumentException("Driver name is required.");

        if (!string.IsNullOrWhiteSpace(DriverId))
            throw new InvalidOperationException(
                "A driver is already assigned to this trip.");

        DriverId = driverId;
        DriverName = driverName.Trim();
    }

    // Clear current driver assignment
    public void ClearDriverAssignment()
    {
        if (Status != TripStatus.Requested)
            throw new InvalidOperationException(
                "Driver assignment can only be cleared when the trip is Requested.");

        DriverId = null;
        DriverName = null;
    }

    // Update trip status using State Pattern
    public void UpdateStatus(TripStatus newStatus)
    {
        if (newStatus == TripStatus.DriverAccepted)
        {
            if (!IsPriceAccepted)
            {
                throw new InvalidOperationException(
                    "Rider must accept the price before a driver can accept the trip.");
            }

            if (string.IsNullOrWhiteSpace(DriverId))
            {
                throw new InvalidOperationException(
                    "A driver must be assigned before accepting the trip.");
            }
        }

        ITripState currentState = TripStateFactory.Create(Status);

        if (!currentState.CanTransitionTo(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change trip status from {Status} to {newStatus}.");
        }

        Status = newStatus;
    }

    // Customer accepts estimated fare
    public void AcceptPrice()
    {
        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Price can only be accepted when the trip is Requested.");
        }

        IsPriceAccepted = true;
    }

    // Customer rejects estimated fare
    public void RejectPrice()
    {
        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Price can only be rejected when the trip is Requested.");
        }

        if (IsPriceAccepted)
        {
            throw new InvalidOperationException(
                "Price has already been accepted.");
        }

        UpdateStatus(TripStatus.Cancelled);
    }

    // Record driver rejection
    public void RegisterDriverRejection(int maxRejections)
    {
        if (maxRejections < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxRejections),
                "Maximum rejections cannot be negative.");
        }

        if (Status != TripStatus.Requested)
        {
            throw new InvalidOperationException(
                "Driver rejection can only be recorded when the trip is Requested.");
        }

        if (!IsPriceAccepted)
        {
            throw new InvalidOperationException(
                "Rider must accept the price before driver matching.");
        }

        if (string.IsNullOrWhiteSpace(DriverId))
        {
            throw new InvalidOperationException(
                "There is no assigned driver to reject this trip.");
        }

        DriverRejectionCount++;

        AddRejectedDriver(DriverId);

        ClearDriverAssignment();

        // Fail only when rejection count exceeds the allowed limit
        if (DriverRejectionCount > maxRejections)
        {
            UpdateStatus(TripStatus.Failed);
        }
    }

    // Store pricing quote
    public void SetQuote(
        double distanceKm,
        double estimatedTimeMinutes,
        decimal estimatedFare)
    {
        if (distanceKm <= 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        if (estimatedTimeMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedTimeMinutes));

        if (estimatedFare < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedFare));

        EstimatedDistanceKm = distanceKm;
        EstimatedTimeMinutes = estimatedTimeMinutes;
        EstimatedFare = estimatedFare;
    }
    // Check whether a driver has already rejected this trip
public bool HasRejectedDriver(string driverId)
{
    if (string.IsNullOrWhiteSpace(driverId))
        return false;

    var rejectedDriverIds =
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(
            RejectedDriverIdsJson) ?? new List<string>();

    return rejectedDriverIds.Contains(
        driverId,
        StringComparer.OrdinalIgnoreCase);
}
// Record driver rejection
private void AddRejectedDriver(string driverId)
{
    var rejectedDriverIds =
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(
            RejectedDriverIdsJson) ?? new List<string>();

    if (!rejectedDriverIds.Contains(
        driverId,
        StringComparer.OrdinalIgnoreCase))
    {
        rejectedDriverIds.Add(driverId);
    }

    RejectedDriverIdsJson =
        System.Text.Json.JsonSerializer.Serialize(rejectedDriverIds);
}
}
