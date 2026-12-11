
namespace SwiftLite.Payment.Application.Contracts;

public class TripPaymentRequestedEvent
{
    public Guid TripId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "VND";

    public string IdempotencyKey { get; set; } = string.Empty;

    public DateTime OccurredAt { get; set; }
}
