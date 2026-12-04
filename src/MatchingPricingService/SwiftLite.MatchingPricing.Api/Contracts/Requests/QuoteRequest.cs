namespace SwiftLite.MatchingPricing.Api.Contracts.Requests;

public class QuoteRequest
{
    public double DistanceKm { get; set; }

    public double EstimatedTimeMinutes { get; set; }

    public decimal SurgeMultiplier { get; set; }

    public decimal ExtraFee { get; set; }

    public decimal PromotionFactor { get; set; }

    public decimal TaxRate { get; set; }

    public decimal CostPerKm { get; set; }

    public decimal CostPerMinute { get; set; }

    public string Strategy { get; set; } = "standard";
}