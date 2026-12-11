using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Repositories;
using SwiftLite.MatchingPricing.Domain.Enums;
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

    public async Task<Driver> RegisterDriverAsync(
        string fullName,
        Location location)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Driver name is required.");

        ArgumentNullException.ThrowIfNull(location);

        var driver = new Driver(fullName, location);

        var savedDriver = await _driverRepository.AddAsync(driver);
        return savedDriver;
    }

    public async Task<bool> TryReserveDriverAsync(string driverId)
{
    if (string.IsNullOrWhiteSpace(driverId))
        throw new ArgumentException("Driver ID is required.");

    return await _driverRepository.TryUpdateStatusAsync(
        driverId,
        DriverStatus.Available,
        DriverStatus.Busy);
}

public async Task<bool> ReleaseDriverAsync(string driverId)
{
    if (string.IsNullOrWhiteSpace(driverId))
        throw new ArgumentException("Driver ID is required.");

    return await _driverRepository.TryUpdateStatusAsync(
        driverId,
        DriverStatus.Busy,
        DriverStatus.Available);
}
    public async Task<bool> GoOnlineAsync(string driverId)
{
    if (string.IsNullOrWhiteSpace(driverId))
        throw new ArgumentException("Driver ID is required.");

    return await _driverRepository.TryUpdateStatusAsync(
        driverId,
        DriverStatus.Offline,
        DriverStatus.Available);
}
}