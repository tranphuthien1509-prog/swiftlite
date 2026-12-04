using Microsoft.EntityFrameworkCore;
using SwiftLite.TripService.Domain.Entities;

namespace SwiftLite.TripService.Infrastructure.Persistence;

public class TripDbContext : DbContext
{
    public TripDbContext(DbContextOptions<TripDbContext> options)
        : base(options)
    {
    }

    public DbSet<Trip> Trips => Set<Trip>();
}