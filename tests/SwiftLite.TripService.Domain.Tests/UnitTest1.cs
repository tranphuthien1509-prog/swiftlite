using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.Tests;

public class TripTests
{
    [Fact]
    public void UpdateStatus_FromRequestedToDriverAccepted_ShouldSucceed()
    {
        var trip = new Trip("Quận 1", "Quận 7");

        trip.AcceptPrice();
        trip.AssignDriver("driver-001", "Nguyen Van A");

        trip.UpdateStatus(TripStatus.DriverAccepted);

        Assert.Equal(TripStatus.DriverAccepted, trip.Status);
    }

    [Fact]
    public void UpdateStatus_FromRequestedToEnRoute_ShouldThrowException()
    {
        // Arrange
        var trip = new Trip("Quận 1", "Quận 7");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => trip.UpdateStatus(TripStatus.EnRoute)
        );
    }
    [Fact]
    public void Constructor_WithEmptyPickupAddress_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(
            () => new Trip("", "Quận 7")
        );
    }

    [Fact]
    public void Constructor_WithEmptyDestinationAddress_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(
            () => new Trip("Quận 1", "")
        );
    }

    [Fact]
    public void Constructor_ShouldTrimAddresses()
    {
        var trip = new Trip("  Quận 1  ", "  Quận 7  ");

        Assert.Equal("Quận 1", trip.PickupAddress);
        Assert.Equal("Quận 7", trip.DestinationAddress);
    }
    [Fact]
    public void UpdateStatus_ThroughCompleteTripLifecycle_ShouldSucceed()
    {
        var trip = new Trip("Quận 1", "Quận 7");

        trip.AcceptPrice();
        trip.AssignDriver("driver-001", "Nguyen Van A");

        trip.UpdateStatus(TripStatus.DriverAccepted);
        trip.UpdateStatus(TripStatus.EnRoute);
        trip.UpdateStatus(TripStatus.PickedUp);
        trip.UpdateStatus(TripStatus.DroppedOff);
        trip.UpdateStatus(TripStatus.PaymentPending);
        trip.UpdateStatus(TripStatus.Paid);

        Assert.Equal(TripStatus.Paid, trip.Status);
    }

    [Fact]
    public void RegisterDriverRejection_ShouldKeepTripRequested_WhenRejectionsDoNotExceedLimit()
    {
        var trip = new Trip("Ben Thanh", "Tan Son Nhat");
        int maxRejections = 3;

        trip.AcceptPrice();

        for (int i = 0; i < 2; i++)
        {
            trip.AssignDriver($"driver-{i}", $"Driver {i}");
            trip.RegisterDriverRejection(maxRejections);
        }

        Assert.Equal(2, trip.DriverRejectionCount);
        Assert.Equal(TripStatus.Requested, trip.Status);
    }

    [Fact]
    public void RegisterDriverRejection_ShouldFailTrip_WhenRejectionsReachLimit()
    {
        var trip = new Trip("Ben Thanh", "Tan Son Nhat");
        int maxRejections = 3;

        trip.AcceptPrice();

        for (int i = 0; i < 3; i++)
        {
            trip.AssignDriver($"driver-{i}", $"Driver {i}");
            trip.RegisterDriverRejection(maxRejections);
        }

        Assert.Equal(3, trip.DriverRejectionCount);
        Assert.Equal(TripStatus.Failed, trip.Status);
    }

    [Fact]
public void AcceptPrice_ShouldSetIsPriceAcceptedToTrue()
{
    var trip = new Trip("UEH", "Airport");

    trip.AcceptPrice();

    Assert.True(trip.IsPriceAccepted);
    Assert.Equal(TripStatus.Requested, trip.Status);
}

[Fact]
public void RejectPrice_ShouldChangeStatusToCancelled()
{
    var trip = new Trip("UEH", "Airport");

    trip.RejectPrice();

    Assert.Equal(TripStatus.Cancelled, trip.Status);
}

[Fact]
public void UpdateStatus_ShouldThrow_WhenPriceNotAccepted()
{
    var trip = new Trip("UEH", "Airport");

    Assert.Throws<InvalidOperationException>(
        () => trip.UpdateStatus(TripStatus.DriverAccepted)
    );
}

    [Fact]
    public void RegisterDriverRejection_ShouldThrow_WhenPriceNotAccepted()
    {
        var trip = new Trip("UEH", "Airport");

        Assert.Throws<InvalidOperationException>(
            () => trip.RegisterDriverRejection(3)
        );
    }

    [Fact]
    public void RegisterDriverRejection_ShouldFail_WhenRejectionsReachLimit()
    {
        var trip = new Trip("UEH", "Airport");

        trip.AcceptPrice();

        for (int i = 0; i < 3; i++)
        {
            trip.AssignDriver($"driver-{i}", $"Driver {i}");
            trip.RegisterDriverRejection(3);
        }

        Assert.Equal(TripStatus.Failed, trip.Status);
        Assert.Equal(3, trip.DriverRejectionCount);
    }
    
}