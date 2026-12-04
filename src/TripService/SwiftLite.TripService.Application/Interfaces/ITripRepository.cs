
using SwiftLite.TripService.Domain.Entities;

namespace SwiftLite.TripService.Application.Interfaces;

public interface ITripRepository
{
    Task AddAsync(Trip trip);

    Task<Trip?> GetByIdAsync(Guid id);

    Task UpdateAsync(Trip trip);
}
