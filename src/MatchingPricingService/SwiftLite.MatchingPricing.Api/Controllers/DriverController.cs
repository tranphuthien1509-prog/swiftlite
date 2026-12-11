
using Microsoft.AspNetCore.Mvc;
using SwiftLite.MatchingPricing.Api.Contracts.Requests;
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Domain.Entities;

namespace SwiftLite.MatchingPricing.Api.Controllers;

[ApiController]
[Route("drivers")]
public class DriverController : ControllerBase
{
    private readonly MatchingService _matchingService;

    public DriverController(MatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDriver(
        [FromBody] CreateDriverRequest request)
    {
        if (request.Latitude < -90 || request.Latitude > 90)
            return BadRequest("Invalid latitude.");

        if (request.Longitude < -180 || request.Longitude > 180)
            return BadRequest("Invalid longitude.");

        try
        {
            var location = new Location(
                request.Latitude,
                request.Longitude);

            var driver = await _matchingService.RegisterDriverAsync(
                request.FullName,
                location);

            return Created("/drivers", driver);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{driverId}/reserve")]
public async Task<IActionResult> ReserveDriver(string driverId)
{
    var success = await _matchingService.TryReserveDriverAsync(driverId);

    if (!success)
    {
        return Conflict(new
        {
            message = "Driver is unavailable or already reserved."
        });
    }

    return Ok(new
    {
        message = "Driver reserved successfully.",
        driverId
    });
}

[HttpPost("{driverId}/release")]
public async Task<IActionResult> ReleaseDriver(string driverId)
{
    var success = await _matchingService.ReleaseDriverAsync(driverId);

    if (!success)
    {
        return Conflict(new
        {
            message = "Driver is not currently reserved."
        });
    }

    return Ok(new
    {
        message = "Driver released successfully.",
        driverId
    });
}

[HttpPost("{driverId}/online")]
public async Task<IActionResult> GoOnline(string driverId)
{
    var success = await _matchingService.GoOnlineAsync(driverId);

    if (!success)
    {
        return Conflict(new
        {
            message = "Driver is already online or unavailable."
        });
    }

    return Ok(new
    {
        message = "Driver is now available.",
        driverId
    });
}
}
