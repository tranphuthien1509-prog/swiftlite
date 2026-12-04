using System.ComponentModel.DataAnnotations;

namespace SwiftLite.TripService.Application.DTOs;

public class CreateTripRequest
{
    [Required(ErrorMessage = "Pickup address is required.")]
    [MinLength(3, ErrorMessage = "Pickup address must be at least 3 characters.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Pickup address cannot contain only whitespace.")]
    public string PickupAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destination address is required.")]
    [MinLength(3, ErrorMessage = "Destination address must be at least 3 characters.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Destination address cannot contain only whitespace.")]
    public string DestinationAddress { get; set; } = string.Empty;
}