using System.Net.Http.Json;
using SwiftLite.TripService.Application.Interfaces;

namespace SwiftLite.TripService.Infrastructure.Services;

public class TripPricingHttpClient : ITripPricingService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public TripPricingHttpClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<decimal> CalculateQuoteAsync(
        double distanceKm,
        double estimatedTimeMinutes)
    {
        var client = _httpClientFactory.CreateClient("PricingClient");

        var request = new
        {
            DistanceKm = distanceKm,
            EstimatedTimeMinutes = estimatedTimeMinutes,
            SurgeMultiplier = 1m,
            ExtraFee = 5000m,
            PromotionFactor = 1m,
            TaxRate = 0.1m,
            CostPerKm = 10000m,
            CostPerMinute = 1000m,
            Strategy = "standard"
        };

        var response = await client.PostAsJsonAsync("api/quote", request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<QuoteResponse>();

        return result?.Price
            ?? throw new InvalidOperationException("Pricing service returned an empty response.");
    }

    private class QuoteResponse
    {
        public decimal Price { get; set; }
        public string Strategy { get; set; } = string.Empty;
    }
}