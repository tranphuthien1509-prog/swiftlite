using Microsoft.AspNetCore.Mvc;
using SwiftLite.MatchingPricing.Api.Contracts.Requests;
using SwiftLite.MatchingPricing.Api.Contracts.Responses;
using SwiftLite.MatchingPricing.Application.Factories;
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Domain.Entities;

namespace SwiftLite.MatchingPricing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuoteController : ControllerBase
{
    private readonly PricingService _pricingService;
    private readonly PricingStrategyFactory _strategyFactory;

    public QuoteController(
        PricingService pricingService,
        PricingStrategyFactory strategyFactory)
    {
        _pricingService = pricingService;
        _strategyFactory = strategyFactory;
    }

    [HttpPost]
    public ActionResult<QuoteResponse> CalculateQuote(
        [FromBody] QuoteRequest request)
    {
        try
        {
            var context = new PricingContext(
                request.DistanceKm,
                request.EstimatedTimeMinutes,
                request.SurgeMultiplier,
                request.ExtraFee,
                request.PromotionFactor,
                request.TaxRate,
                request.CostPerKm,
                request.CostPerMinute
            );

            var strategy = _strategyFactory.Create(request.Strategy);

            var price = _pricingService.Calculate(context, strategy);

            return Ok(new QuoteResponse
            {
                Price = price,
                Strategy = request.Strategy
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}