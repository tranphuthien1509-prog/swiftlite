
namespace SwiftLite.MatchingPricing.Api.Contracts.Requests;

public class CreateDriverRequest
{
    public string FullName { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }
}
