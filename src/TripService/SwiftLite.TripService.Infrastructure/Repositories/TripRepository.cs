
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Infrastructure.Persistence;

namespace SwiftLite.TripService.Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
    private readonly TripDbContext _context;

    public TripRepository(TripDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Trip trip)
    {
        await _context.Trips.AddAsync(trip);

        await _context.SaveChangesAsync();
    }

    public async Task<Trip?> GetByIdAsync(Guid id)
    {
        return await _context.Trips.FindAsync(id);
    }

    public async Task UpdateAsync(Trip trip)
    {
        _context.Trips.Update(trip);

        await _context.SaveChangesAsync();
    }
}
