using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Repositories;

namespace SwiftLite.MatchingPricing.Application.Services;

public class MatchingService
{
    private readonly IDriverRepository _driverRepository;

    public MatchingService(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<IReadOnlyList<Driver>> FindNearestDriversAsync(
        Location pickupLocation,
        int limit = 5)
    {
        ArgumentNullException.ThrowIfNull(pickupLocation);

        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit));

        return await _driverRepository.FindNearestAvailableAsync(
            pickupLocation,
            limit);
    }
}