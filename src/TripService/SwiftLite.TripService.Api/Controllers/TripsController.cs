using Microsoft.AspNetCore.Mvc;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Services;

namespace SwiftLite.TripService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    private readonly TripApplicationService _tripService;

    public TripsController(TripApplicationService tripService)
    {
        _tripService = tripService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTrip(
        [FromBody] CreateTripRequest request)
    {
        var trip = await _tripService.CreateTripAsync(request);

        return StatusCode(StatusCodes.Status201Created, trip);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTripById(Guid id)
    {
        var trip = await _tripService.GetTripByIdAsync(id);

        if (trip == null)
        {
            return NotFound(new
            {
                message = "Trip not found."
            });
        }

        return Ok(trip);
    }


    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTripStatus(
        Guid id,
        [FromBody] UpdateTripStatusRequest request)
    {
        try
        {
            var trip = await _tripService.UpdateTripStatusAsync(id, request);

            if (trip == null)
            {
                return NotFound(new
                {
                    message = "Trip not found."
                });
            }

            return Ok(trip);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("{id:guid}/accept-price")]
public async Task<IActionResult> AcceptPrice(Guid id)
{
    try
    {
        var trip = await _tripService.AcceptPriceAsync(id);

        if (trip == null)
            return NotFound(new { message = "Trip not found." });

        return Ok(trip);
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

[HttpPost("{id:guid}/reject-price")]
public async Task<IActionResult> RejectPrice(Guid id)
{
    try
    {
        var trip = await _tripService.RejectPriceAsync(id);

        if (trip == null)
            return NotFound(new { message = "Trip not found." });

        return Ok(trip);
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

}