
using SwiftLite.Payment.Domain.Enums;

namespace SwiftLite.Payment.Domain.Entities;

public class Refund
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PaymentId { get; private set; }

    public decimal Amount { get; private set; }

    public string Reason { get; private set; }

    public string IdempotencyKey { get; private set; }

    public RefundStatus Status { get; private set; } = RefundStatus.Pending;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; private set; }

    public Refund(
        Guid paymentId,
        decimal amount,
        string reason,
        string idempotencyKey)
    {
        if (paymentId == Guid.Empty)
            throw new ArgumentException("Payment ID is required.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Refund reason is required.");

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key is required.");

        PaymentId = paymentId;
        Amount = amount;
        Reason = reason.Trim();
        IdempotencyKey = idempotencyKey.Trim();
    }

    public void MarkAsProcessing()
    {
        if (Status != RefundStatus.Pending)
            throw new InvalidOperationException(
                "Only pending refunds can be processed.");

        Status = RefundStatus.Processing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsSucceeded()
    {
        if (Status != RefundStatus.Processing)
            throw new InvalidOperationException(
                "Only processing refunds can succeed.");

        Status = RefundStatus.Succeeded;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        if (Status != RefundStatus.Processing)
            throw new InvalidOperationException(
                "Only processing refunds can fail.");

        Status = RefundStatus.Failed;
        UpdatedAt = DateTime.UtcNow;
    }
}
