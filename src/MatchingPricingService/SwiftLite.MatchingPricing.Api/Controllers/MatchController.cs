
using Microsoft.AspNetCore.Mvc;
using SwiftLite.MatchingPricing.Api.Contracts.Requests;
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Domain.Entities;

namespace SwiftLite.MatchingPricing.Api.Controllers;

[ApiController]
[Route("match")]
public class MatchController : ControllerBase
{
    private readonly MatchingService _matchingService;

    public MatchController(MatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    [HttpPost]
    public async Task<IActionResult> Match(
        [FromBody] MatchRequest request)
    {
        if (request.Latitude < -90 || request.Latitude > 90)
            return BadRequest("Latitude must be between -90 and 90.");

        if (request.Longitude < -180 || request.Longitude > 180)
            return BadRequest("Longitude must be between -180 and 180.");

        if (request.Limit <= 0)
            return BadRequest("Limit must be greater than 0.");

        var pickupLocation = new Location(
            request.Latitude,
            request.Longitude);

        var drivers = await _matchingService.FindNearestDriversAsync(
            pickupLocation,
            request.Limit);

        return Ok(drivers);
    }
}
