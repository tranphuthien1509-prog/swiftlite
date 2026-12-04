
namespace SwiftLite.MatchingPricing.Api.Contracts.Requests;

public class MatchRequest
{
    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int Limit { get; set; } = 5;
}
