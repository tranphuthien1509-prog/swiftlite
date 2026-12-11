
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Repositories;
using Xunit;
using SwiftLite.MatchingPricing.Domain.Enums;

namespace SwiftLite.MatchingPricing.Tests;

public class MatchingServiceTests
{
    private class FakeDriverRepository : IDriverRepository
    {
        public Task<IReadOnlyList<Driver>> FindNearestAvailableAsync(
            Location location,
            int limit)
        {
            IReadOnlyList<Driver> drivers = new List<Driver>
            {
                new Driver(
                    "Nguyen Van A",
                    new Location(10.7769, 106.7009))
            };

            return Task.FromResult(drivers);
        }

        public Task<Driver> AddAsync(Driver driver)
        {
            return Task.FromResult(driver);
        }
        public Task<bool> TryUpdateStatusAsync(
        string driverId,
        DriverStatus expectedStatus,
        DriverStatus newStatus)
        {
            return Task.FromResult(true);
        }
    }

    [Fact]
    public async Task FindNearestDriversAsync_ShouldReturnDrivers()
    {
        // Arrange
        var repository = new FakeDriverRepository();
        var service = new MatchingService(repository);
        var location = new Location(10.7760, 106.7000);

        // Act
        var result = await service.FindNearestDriversAsync(location);

        // Assert
        Assert.Single(result);
        Assert.Equal("Nguyen Van A", result[0].FullName);
    }

    [Fact]
    public async Task FindNearestDriversAsync_WithNullLocation_ShouldThrowException()
    {
        // Arrange
        var service = new MatchingService(new FakeDriverRepository());

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.FindNearestDriversAsync(null!)
        );
    }

    [Fact]
    public async Task FindNearestDriversAsync_WithInvalidLimit_ShouldThrowException()
    {
        // Arrange
        var service = new MatchingService(new FakeDriverRepository());
        var location = new Location(10.7760, 106.7000);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.FindNearestDriversAsync(location, 0)
        );
    }
}
