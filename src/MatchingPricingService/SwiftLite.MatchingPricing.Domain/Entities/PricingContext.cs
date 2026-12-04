namespace SwiftLite.MatchingPricing.Domain.Entities;

public class PricingContext
{
    public double DistanceKm { get; }
    public double EstimatedTimeMinutes { get; }

    public decimal SurgeMultiplier { get; }
    public decimal ExtraFee { get; }
    public decimal PromotionFactor { get; }
    public decimal TaxRate { get; }

    public decimal CostPerKm { get; }
    public decimal CostPerMinute { get; }

    public PricingContext(
        double distanceKm,
        double estimatedTimeMinutes,
        decimal surgeMultiplier,
        decimal extraFee,
        decimal promotionFactor,
        decimal taxRate,
        decimal costPerKm,
        decimal costPerMinute)
    {
        if (distanceKm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        if (estimatedTimeMinutes < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedTimeMinutes));

        if (surgeMultiplier < 0)
            throw new ArgumentOutOfRangeException(nameof(surgeMultiplier));

        if (extraFee < 0)
            throw new ArgumentOutOfRangeException(nameof(extraFee));

        if (promotionFactor < 0)
            throw new ArgumentOutOfRangeException(nameof(promotionFactor));

        if (taxRate < 0)
            throw new ArgumentOutOfRangeException(nameof(taxRate));

        if (costPerKm < 0)
            throw new ArgumentOutOfRangeException(nameof(costPerKm));

        if (costPerMinute < 0)
            throw new ArgumentOutOfRangeException(nameof(costPerMinute));

        DistanceKm = distanceKm;
        EstimatedTimeMinutes = estimatedTimeMinutes;
        SurgeMultiplier = surgeMultiplier;
        ExtraFee = extraFee;
        PromotionFactor = promotionFactor;
        TaxRate = taxRate;
        CostPerKm = costPerKm;
        CostPerMinute = costPerMinute;
    }
}