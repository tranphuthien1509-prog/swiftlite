using SwiftLite.MatchingPricing.Domain.Enums;

namespace SwiftLite.MatchingPricing.Domain.Entities;

public class Driver
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();

    public string FullName { get; private set; }

    public Location Location { get; private set; }

    public DriverStatus Status { get; private set; } = DriverStatus.Offline;

    public Driver(string fullName, Location location, string? id = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Driver name is required.");

        FullName = fullName.Trim();
        Location = location ?? throw new ArgumentNullException(nameof(location));
        if(!string.IsNullOrWhiteSpace(id))
            Id = id;
    }

    public void UpdateLocation(Location location)
    {
        Location = location ?? throw new ArgumentNullException(nameof(location));
    }

    public void UpdateStatus(DriverStatus status)
    {
        Status = status;
    }
}