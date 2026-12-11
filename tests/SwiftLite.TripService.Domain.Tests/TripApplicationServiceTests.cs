
using Moq;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Application.Services;
using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Domain.Enums;
using Xunit;

namespace SwiftLite.TripService.Domain.Tests;

public class TripApplicationServiceTests
{
    private readonly Mock<ITripRepository> _repositoryMock;
    private readonly Mock<IMatchingService> _matchingServiceMock;
    private readonly Mock<ITripPricingService> _pricingServiceMock;
    private readonly Mock<IOutboxService> _outboxServiceMock;
    private readonly TripApplicationService _service;

    public TripApplicationServiceTests()
    {
        _repositoryMock = new Mock<ITripRepository>();
        _matchingServiceMock = new Mock<IMatchingService>();
        _pricingServiceMock = new Mock<ITripPricingService>();
        _outboxServiceMock = new Mock<IOutboxService>();

        _service = new TripApplicationService(
            _repositoryMock.Object,
            _matchingServiceMock.Object,
            _pricingServiceMock.Object,
            _outboxServiceMock.Object
        );
    }

    [Fact]
    public async Task CreateTripAsync_ShouldCreateTripSuccessfully()
    {
        // Arrange
        var request = new CreateTripRequest
        {
            PickupAddress = "Ben Thanh Market",
            DestinationAddress = "Tan Son Nhat Airport",
            PickupLatitude = 10.7721,
            PickupLongitude = 106.6983,
            DestinationLatitude = 10.8188,
            DestinationLongitude = 106.6519
        };

        _pricingServiceMock
            .Setup(x => x.CalculateQuoteAsync(
                It.IsAny<double>(),
                It.IsAny<double>()))
            .ReturnsAsync(150000m);

        // Act
        var result = await _service.CreateTripAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Ben Thanh Market", result.PickupAddress);
        Assert.Equal("Tan Son Nhat Airport", result.DestinationAddress);
        Assert.True(result.EstimatedDistanceKm > 0);
        Assert.True(result.EstimatedTimeMinutes > 0);
        Assert.Equal(150000m, result.EstimatedFare);

        _pricingServiceMock.Verify(
            x => x.CalculateQuoteAsync(
                It.IsAny<double>(),
                It.IsAny<double>()),
            Times.Once
        );

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Trip>()),
            Times.Once
        );
    }

    [Fact]
    public async Task GetTripByIdAsync_ShouldReturnTrip_WhenTripExists()
    {
        // Arrange
        var trip = new Trip(
            "Ben Thanh Market",
            "Tan Son Nhat Airport"
        );

        _repositoryMock
            .Setup(x => x.GetByIdAsync(trip.Id))
            .ReturnsAsync(trip);

        // Act
        var result = await _service.GetTripByIdAsync(trip.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(trip.Id, result.Id);
        Assert.Equal("Ben Thanh Market", result.PickupAddress);

        _repositoryMock.Verify(
            x => x.GetByIdAsync(trip.Id),
            Times.Once
        );
    }

    [Fact]
    public async Task UpdateTripStatusAsync_ShouldUpdateTripSuccessfully()
    {
        // Arrange
        var trip = new Trip(
            "Ben Thanh Market",
            "Tan Son Nhat Airport"
        );

        trip.AcceptPrice();
        trip.AssignDriver("driver-001", "Nguyen Van A");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(trip.Id))
            .ReturnsAsync(trip);

        var request = new UpdateTripStatusRequest
        {
            Status = TripStatus.DriverAccepted
        };

        // Act
        var result = await _service.UpdateTripStatusAsync(
            trip.Id,
            request
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(TripStatus.DriverAccepted, result.Status);

        _repositoryMock.Verify(
            x => x.UpdateAsync(trip),
            Times.Once
        );

        _outboxServiceMock.Verify(
            x => x.SaveAsync(
                It.IsAny<string>(),
                It.IsAny<TripPaymentRequestedEvent>()),
            Times.Never
        );
    }

    [Fact]
    public async Task UpdateTripStatusAsync_ShouldReturnNull_WhenTripNotFound()
    {
        // Arrange
        var tripId = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(tripId))
            .ReturnsAsync((Trip?)null);

        var request = new UpdateTripStatusRequest
        {
            Status = TripStatus.DriverAccepted
        };

        // Act
        var result = await _service.UpdateTripStatusAsync(
            tripId,
            request
        );

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Trip>()),
            Times.Never
        );

        _outboxServiceMock.Verify(
            x => x.SaveAsync(
                It.IsAny<string>(),
                It.IsAny<TripPaymentRequestedEvent>()),
            Times.Never
        );
    }

    [Fact]
    public async Task UpdateTripStatusAsync_ShouldCreatePaymentEvent_WhenTripBecomesPaymentPending()
    {
        // Arrange
        var trip = CreateDroppedOffTrip();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(trip.Id))
            .ReturnsAsync(trip);

        var request = new UpdateTripStatusRequest
        {
            Status = TripStatus.PaymentPending
        };

        // Act
        var result = await _service.UpdateTripStatusAsync(
            trip.Id,
            request
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(TripStatus.PaymentPending, result.Status);

        _outboxServiceMock.Verify(
            x => x.SaveAsync(
                "ride.payment.requested",
                It.Is<TripPaymentRequestedEvent>(e =>
                    e.TripId == trip.Id &&
                    e.Amount == 150000m &&
                    e.Currency == "VND" &&
                    e.IdempotencyKey == $"trip-payment-{trip.Id:N}"
                )),
            Times.Once
        );

        _repositoryMock.Verify(
            x => x.UpdateAsync(trip),
            Times.Once
        );
    }

    [Fact]
    public async Task UpdateTripStatusAsync_ShouldNotCreatePaymentEvent_WhenStatusIsNotPaymentPending()
    {
        // Arrange
        var trip = new Trip(
            "Ben Thanh Market",
            "Tan Son Nhat Airport"
        );

        trip.AcceptPrice();
        trip.AssignDriver("driver-001", "Nguyen Van A");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(trip.Id))
            .ReturnsAsync(trip);

        var request = new UpdateTripStatusRequest
        {
            Status = TripStatus.DriverAccepted
        };

        // Act
        await _service.UpdateTripStatusAsync(
            trip.Id,
            request
        );

        // Assert
        _outboxServiceMock.Verify(
            x => x.SaveAsync(
                It.IsAny<string>(),
                It.IsAny<TripPaymentRequestedEvent>()),
            Times.Never
        );
    }

    private static Trip CreateDroppedOffTrip()
    {
        var trip = new Trip(
            "Ben Thanh Market",
            "Tan Son Nhat Airport"
        );

        trip.SetQuote(
            10,
            20,
            150000m
        );

        trip.AcceptPrice();
        trip.AssignDriver("driver-001", "Nguyen Van A");

        trip.UpdateStatus(TripStatus.DriverAccepted);
        trip.UpdateStatus(TripStatus.EnRoute);
        trip.UpdateStatus(TripStatus.PickedUp);
        trip.UpdateStatus(TripStatus.DroppedOff);

        return trip;
    }
}
