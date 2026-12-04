using Moq;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Application.Services;
using Xunit;
using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Domain.Tests;

public class TripApplicationServiceTests
{
    private readonly Mock<ITripRepository> _repositoryMock;
    private readonly TripApplicationService _service;

    public TripApplicationServiceTests()
    {
        _repositoryMock = new Mock<ITripRepository>();
        _service = new TripApplicationService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateTripAsync_ShouldCreateTripSuccessfully()
    {
        // Arrange
        var request = new CreateTripRequest
        {
            PickupAddress = "Ben Thanh Market",
            DestinationAddress = "Tan Son Nhat Airport"
        };

        // Act
        var result = await _service.CreateTripAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Ben Thanh Market", result.PickupAddress);
        Assert.Equal("Tan Son Nhat Airport", result.DestinationAddress);

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<SwiftLite.TripService.Domain.Entities.Trip>()),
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
    }
}