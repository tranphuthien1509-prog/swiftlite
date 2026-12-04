using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Interfaces;

namespace SwiftLite.MatchingPricing.Domain.PricingStrategies;

public class SurgePricing : IPricingStrategy
{
    public decimal CalculatePrice(PricingContext context)
    {
        decimal distanceCost =
            (decimal)context.DistanceKm * context.CostPerKm;

        decimal timeCost =
            (decimal)context.EstimatedTimeMinutes * context.CostPerMinute;

        decimal baseFare = distanceCost + timeCost;

        decimal price =
            baseFare * context.SurgeMultiplier
            + context.ExtraFee * (1 + context.TaxRate);

        return price;
    }
}