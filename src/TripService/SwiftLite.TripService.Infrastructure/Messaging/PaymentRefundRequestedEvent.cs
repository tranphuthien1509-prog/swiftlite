namespace SwiftLite.TripService.Infrastructure.Messaging;

public class PaymentRefundRequestedEvent
{
    public Guid PaymentId { get; set; }
    public Guid TripId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
}