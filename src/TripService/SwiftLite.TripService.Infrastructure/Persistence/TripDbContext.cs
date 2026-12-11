
using Microsoft.EntityFrameworkCore;
using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Infrastructure.Messaging.Entities;
namespace SwiftLite.TripService.Infrastructure.Persistence;

public class TripDbContext : DbContext
{
    public TripDbContext(DbContextOptions<TripDbContext> options)
        : base(options)
    {
    }

    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<OutboxMessage> OutboxMessages
    => Set<OutboxMessage>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Trip>()
        .Property(t => t.EstimatedFare)
        .HasPrecision(18, 2);

    modelBuilder.ApplyConfigurationsFromAssembly(
        typeof(TripDbContext).Assembly);
}
}
