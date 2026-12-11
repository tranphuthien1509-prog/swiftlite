namespace SwiftLite.TripService.Infrastructure.Messaging;

public class PaymentSucceededEvent
{
    public Guid PaymentId { get; set; }
    public Guid TripId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";
    public DateTime OccurredAt { get; set; }
}