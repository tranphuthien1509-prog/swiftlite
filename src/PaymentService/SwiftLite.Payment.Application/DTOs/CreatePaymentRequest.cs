
namespace SwiftLite.Payment.Application.DTOs;

public class CreatePaymentRequest
{
    public Guid TripId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "VND";

    public string IdempotencyKey { get; set; } = string.Empty;

    public string? PaymentToken { get; set; }
}
