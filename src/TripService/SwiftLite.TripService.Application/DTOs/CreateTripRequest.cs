
using System.ComponentModel.DataAnnotations;

namespace SwiftLite.TripService.Application.DTOs;

public class CreateTripRequest
{
    [Required(ErrorMessage = "Pickup address is required.")]
    [MinLength(3)]
    [RegularExpression(@".*\S.*")]
    public string PickupAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destination address is required.")]
    [MinLength(3)]
    [RegularExpression(@".*\S.*")]
    public string DestinationAddress { get; set; } = string.Empty;

    [Range(-90, 90)]
    public double PickupLatitude { get; set; }

    [Range(-180, 180)]
    public double PickupLongitude { get; set; }

    [Range(-90, 90)]
    public double DestinationLatitude { get; set; }

    [Range(-180, 180)]
    public double DestinationLongitude { get; set; }
}
