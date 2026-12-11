namespace SwiftLite.MatchingPricing.Infrastructure.Settings;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } =
        "mongodb://localhost:27018";

    public string DatabaseName { get; set; } =
        "SwiftLite_MatchingDb";
}