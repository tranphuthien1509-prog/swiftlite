
using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.PricingStrategies;
using Xunit;

namespace SwiftLite.MatchingPricing.Tests;

public class PricingStrategyTests
{
    private static PricingContext CreateContext()
    {
        return new PricingContext(
            distanceKm: 10,
            estimatedTimeMinutes: 20,
            surgeMultiplier: 1.5m,
            extraFee: 10000m,
            promotionFactor: 0.8m,
            taxRate: 0.1m,
            costPerKm: 5000m,
            costPerMinute: 1000m
        );
    }

    [Fact]
    public void StandardPricing_ShouldReturnCorrectPrice()
    {
        var strategy = new StandardPricing();
        var context = CreateContext();

        var result = strategy.CalculatePrice(context);

        Assert.Equal(81000m, result);
    }

    [Fact]
    public void SurgePricing_ShouldReturnCorrectPrice()
    {
        var strategy = new SurgePricing();
        var context = CreateContext();

        var result = strategy.CalculatePrice(context);

        Assert.Equal(116000m, result);
    }

    [Fact]
    public void PromotionPricing_ShouldReturnCorrectPrice()
    {
        var strategy = new PromotionPricing();
        var context = CreateContext();

        var result = strategy.CalculatePrice(context);

        Assert.Equal(78800m, result);
    }
}
