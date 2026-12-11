
using MongoDB.Bson;
using MongoDB.Driver;
using SwiftLite.MatchingPricing.Infrastructure.Settings;

namespace SwiftLite.MatchingPricing.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(MongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }

    public async Task EnsureIndexesAsync()
    {
        var drivers = GetCollection<BsonDocument>("drivers");

        var index = new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys
                .Geo2DSphere("location"),
            new CreateIndexOptions
            {
                Name = "location_2dsphere"
            });

        await drivers.Indexes.CreateOneAsync(index);
    }
}
