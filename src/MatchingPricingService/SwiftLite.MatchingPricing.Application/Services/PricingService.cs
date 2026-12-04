using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.Interfaces;

namespace SwiftLite.MatchingPricing.Application.Services;

public class PricingService
{
    public decimal Calculate(
        PricingContext context,
        IPricingStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(strategy);

        decimal price = strategy.CalculatePrice(context);

        if (price < 0)
            throw new InvalidOperationException("Price cannot be negative.");

        return price;
    }
}