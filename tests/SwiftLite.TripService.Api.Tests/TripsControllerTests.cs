
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SwiftLite.TripService.Infrastructure.Persistence;
using Xunit;

namespace SwiftLite.TripService.Api.Tests;

public class TripsControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public TripsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateTrip_ShouldReturnBadRequest_WhenPickupAddressIsMissing()
    {
        // Arrange
        var request = new
        {
            destinationAddress = "Tan Son Nhat Airport"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/trips",
            request
        );

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTrip_ShouldSaveTripToDatabase_AndReturnTrip()
    {
        // Arrange
        var request = new
        {
            pickupAddress = "Ben Thanh Market",
            destinationAddress = "Tan Son Nhat Airport",
            pickupLatitude = 10.7721,
            pickupLongitude = 106.6983,
            destinationLatitude = 10.8188,
            destinationLongitude = 106.6519
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/trips",
            request
        );

        // Assert HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdTrip = await response.Content
            .ReadFromJsonAsync<TripResponse>();

        Assert.NotNull(createdTrip);
        Assert.NotEqual(Guid.Empty, createdTrip.Id);
        Assert.Equal("Ben Thanh Market", createdTrip.PickupAddress);
        Assert.Equal("Tan Son Nhat Airport", createdTrip.DestinationAddress);

        // Assert database persistence
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<TripDbContext>();

        var savedTrip = await dbContext.Trips
            .AsNoTracking()
            .FirstOrDefaultAsync(trip => trip.Id == createdTrip.Id);

        Assert.NotNull(savedTrip);
        Assert.Equal("Ben Thanh Market", savedTrip.PickupAddress);
        Assert.Equal("Tan Son Nhat Airport", savedTrip.DestinationAddress);
        Assert.True(savedTrip.EstimatedDistanceKm > 0);
        Assert.True(savedTrip.EstimatedTimeMinutes > 0);
        Assert.Equal(150000m, savedTrip.EstimatedFare);
    }

    [Fact]
    public async Task GetTrip_ShouldReturnOk_WhenTripExists()
    {
        await ClearTripsAsync();

        // Arrange
        var trip = await CreateTripAsync();

        // Act
        var response = await _client.GetAsync(
            $"/api/trips/{trip.Id}"
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<TripResponse>();

        Assert.NotNull(result);
        Assert.Equal(trip.Id, result.Id);
        Assert.Equal(trip.PickupAddress, result.PickupAddress);
        Assert.Equal(trip.DestinationAddress, result.DestinationAddress);
    }

    [Fact]
    public async Task GetTrip_ShouldReturnNotFound_WhenTripDoesNotExist()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync(
            $"/api/trips/{unknownId}"
        );

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateTripStatus_ShouldReturnOk_WhenTransitionIsValid()
    {
        // Arrange
        var trip = await CreateTripAsync();

        // Rider accepts the price
        var acceptPriceResponse = await _client.PostAsync(
            $"/api/trips/{trip.Id}/accept-price",
            null
        );

        Assert.Equal(HttpStatusCode.OK, acceptPriceResponse.StatusCode);

        var request = new
        {
            status = 1 // DriverAccepted
        };

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/trips/{trip.Id}",
            request
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<TripResponse>();

        Assert.NotNull(result);
        Assert.Equal(1, result.Status);
    }

    private async Task<TripResponse> CreateTripAsync()
    {
        var request = new
        {
            pickupAddress = "Ben Thanh Market",
            destinationAddress = "Tan Son Nhat Airport",
            pickupLatitude = 10.7721,
            pickupLongitude = 106.6983,
            destinationLatitude = 10.8188,
            destinationLongitude = 106.6519
        };

        var response = await _client.PostAsJsonAsync(
            "/api/trips",
            request
        );

        response.EnsureSuccessStatusCode();

        var trip = await response.Content
            .ReadFromJsonAsync<TripResponse>();

        Assert.NotNull(trip);

        return trip;
    }

    private async Task ClearTripsAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<TripDbContext>();

        await dbContext.Trips.ExecuteDeleteAsync();
    }

    private class TripResponse
    {
        public Guid Id { get; set; }

        public string PickupAddress { get; set; } = string.Empty;

        public string DestinationAddress { get; set; } = string.Empty;

        public int Status { get; set; }
    }
}
