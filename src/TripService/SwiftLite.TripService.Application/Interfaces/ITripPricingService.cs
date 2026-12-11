namespace SwiftLite.TripService.Application.Interfaces;

public interface ITripPricingService
{
    Task<decimal> CalculateQuoteAsync(
        double distanceKm,
        double estimatedTimeMinutes);
}