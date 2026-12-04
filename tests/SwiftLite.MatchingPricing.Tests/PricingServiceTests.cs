
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Domain.Entities;
using SwiftLite.MatchingPricing.Domain.PricingStrategies;
using Xunit;

namespace SwiftLite.MatchingPricing.Tests;

public class PricingServiceTests
{
    [Fact]
    public void Calculate_ShouldReturnCorrectPrice()
    {
        // Arrange
        var service = new PricingService();

        var context = new PricingContext(
            distanceKm: 10,
            estimatedTimeMinutes: 20,
            surgeMultiplier: 1.5m,
            extraFee: 10000m,
            promotionFactor: 0.8m,
            taxRate: 0.1m,
            costPerKm: 5000m,
            costPerMinute: 1000m
        );

        var strategy = new StandardPricing();

        // Act
        var result = service.Calculate(context, strategy);

        // Assert
        Assert.Equal(81000m, result);
    }

    [Fact]
    public void Calculate_WithNullContext_ShouldThrowException()
    {
        var service = new PricingService();
        var strategy = new StandardPricing();

        Assert.Throws<ArgumentNullException>(
            () => service.Calculate(null!, strategy)
        );
    }

    [Fact]
    public void Calculate_WithNullStrategy_ShouldThrowException()
    {
        var service = new PricingService();

        var context = new PricingContext(
            10, 20, 1.5m, 10000m, 0.8m, 0.1m, 5000m, 1000m
        );

        Assert.Throws<ArgumentNullException>(
            () => service.Calculate(context, null!)
        );
    }
}
