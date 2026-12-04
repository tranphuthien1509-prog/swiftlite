namespace SwiftLite.MatchingPricing.Domain.Entities;

public class Location
{
    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    public Location(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude));

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude));

        Latitude = latitude;
        Longitude = longitude;
    }
}