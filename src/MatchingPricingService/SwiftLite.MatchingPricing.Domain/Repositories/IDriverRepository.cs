using SwiftLite.MatchingPricing.Domain.Entities;

namespace SwiftLite.MatchingPricing.Domain.Repositories;

public interface IDriverRepository
{
    Task<IReadOnlyList<Driver>> FindNearestAvailableAsync(
        Location location,
        int limit);
}