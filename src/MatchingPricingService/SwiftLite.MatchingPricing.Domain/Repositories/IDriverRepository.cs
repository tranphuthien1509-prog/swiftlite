using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Enums;

namespace SwiftLite.MatchingPricing.Domain.Repositories;

public interface IDriverRepository
{
    Task<IReadOnlyList<Driver>> FindNearestAvailableAsync(
        Location location,
        int limit);

    Task<Driver> AddAsync(Driver driver);

    Task<bool> TryUpdateStatusAsync(
        string driverId,
        DriverStatus expectedStatus,
        DriverStatus newStatus);
}