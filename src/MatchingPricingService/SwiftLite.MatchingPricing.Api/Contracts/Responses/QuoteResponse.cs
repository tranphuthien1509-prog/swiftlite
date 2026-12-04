namespace SwiftLite.MatchingPricing.Api.Contracts.Responses;

public class QuoteResponse
{
    public decimal Price { get; set; }

    public string Strategy { get; set; } = string.Empty;
}