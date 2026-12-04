
using MongoDB.Bson;
using MongoDB.Driver;
using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Enums;
using SwiftLite.MatchingPricing.Domain.Repositories;
using SwiftLite.MatchingPricing.Infrastructure.Persistence;

namespace SwiftLite.MatchingPricing.Infrastructure.Repositories;

public class MongoDriverRepository : IDriverRepository
{
    private readonly IMongoCollection<BsonDocument> _drivers;

    public MongoDriverRepository(MongoDbContext context)
    {
        _drivers = context.GetCollection<BsonDocument>("drivers");
    }

    public async Task<IReadOnlyList<Driver>> FindNearestAvailableAsync(
        Location location,
        int limit)
    {
        if (location == null)
            throw new ArgumentNullException(nameof(location));

        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit));

        var point = new BsonDocument
        {
            { "type", "Point" },
            {
                "coordinates",
                new BsonArray
                {
                    location.Longitude,
                    location.Latitude
                }
            }
        };

        var geoNearStage = new BsonDocument(
            "$geoNear",
            new BsonDocument
            {
                { "near", point },
                { "distanceField", "distance" },
                { "spherical", true },
                {
                    "query",
                    new BsonDocument("status", "Available")
                }
            });

        var documents = await _drivers.Aggregate()
            .AppendStage<BsonDocument>(geoNearStage)
            .Limit(limit)
            .ToListAsync();

        var result = new List<Driver>();

        foreach (var document in documents)
        {
            var coordinates = document["location"]["coordinates"]
                .AsBsonArray;

            var driverLocation = new Location(
                coordinates[1].ToDouble(),
                coordinates[0].ToDouble());

            var driver = new Driver(
                document["fullName"].AsString,
                driverLocation);

            driver.UpdateStatus(DriverStatus.Available);

            result.Add(driver);
        }

        return result;
    }
}
