using SwiftLite.MatchingPricing.Domain.Interfaces;
using SwiftLite.MatchingPricing.Domain.PricingStrategies;

namespace SwiftLite.MatchingPricing.Application.Factories;

public class PricingStrategyFactory
{
    public IPricingStrategy Create(string strategyName)
    {
        return strategyName.Trim().ToLowerInvariant() switch
        {
            "standard" => new StandardPricing(),
            "surge" => new SurgePricing(),
            "promotion" => new PromotionPricing(),

            _ => throw new ArgumentException(
                "Unknown pricing strategy.",
                nameof(strategyName))
        };
    }
}