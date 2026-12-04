using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Application.DTOs;

public class UpdateTripStatusRequest
{
    public TripStatus Status { get; set; }
}