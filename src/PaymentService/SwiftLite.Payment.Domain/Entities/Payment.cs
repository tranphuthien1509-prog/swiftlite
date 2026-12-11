
using SwiftLite.Payment.Domain.Enums;

namespace SwiftLite.Payment.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid TripId { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = "VND";

    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;

    public string IdempotencyKey { get; private set; }

    public string? PaymentToken { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; private set; }

    public Payment(
        Guid tripId,
        decimal amount,
        string idempotencyKey,
        string currency = "VND",
        string? paymentToken = null)
    {
        if (tripId == Guid.Empty)
            throw new ArgumentException("Trip ID is required.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key is required.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.");

        TripId = tripId;
        Amount = amount;
        IdempotencyKey = idempotencyKey.Trim();
        Currency = currency.Trim().ToUpperInvariant();
        PaymentToken = paymentToken;
    }

    public void MarkAsProcessing()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException(
                "Only pending payments can be processed.");

        Status = PaymentStatus.Processing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsSucceeded()
    {
        if (Status != PaymentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing payments can succeed.");

        Status = PaymentStatus.Succeeded;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        if (Status != PaymentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing payments can fail.");

        Status = PaymentStatus.Failed;
        UpdatedAt = DateTime.UtcNow;
    }
}
