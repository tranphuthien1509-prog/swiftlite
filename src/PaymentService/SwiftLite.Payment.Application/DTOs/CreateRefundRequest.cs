
using System.ComponentModel.DataAnnotations;

namespace SwiftLite.Payment.Application.DTOs;

public class CreateRefundRequest
{
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Amount { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    public string IdempotencyKey { get; set; } = string.Empty;
}
