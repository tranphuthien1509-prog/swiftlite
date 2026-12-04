using SwiftLite.MatchingPricing.Domain.Entities;

namespace SwiftLite.MatchingPricing.Domain.Interfaces;

public interface IPricingStrategy
{
    decimal CalculatePrice(PricingContext context);
}