using SwiftLite.TripService.Application.DTOs;

namespace SwiftLite.TripService.Application.Interfaces;

public interface IMatchingService
{
    Task<IReadOnlyList<MatchingDriverDto>> FindNearestDriversAsync(
        double latitude,
        double longitude,
        int limit);

    Task<bool> TryReserveDriverAsync(string driverId);

    Task<bool> ReleaseDriverAsync(string driverId);
}