
using SwiftLite.Payment.Domain.Enums;

namespace SwiftLite.Payment.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PaymentId { get; private set; }

    public LedgerEntryType EntryType { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = "VND";

    public string Description { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public LedgerEntry(
        Guid paymentId,
        LedgerEntryType entryType,
        decimal amount,
        string description,
        string currency = "VND")
    {
        if (paymentId == Guid.Empty)
            throw new ArgumentException("Payment ID is required.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        PaymentId = paymentId;
        EntryType = entryType;
        Amount = amount;
        Description = description.Trim();
        Currency = string.IsNullOrWhiteSpace(currency)
            ? throw new ArgumentException("Currency is required.")
            : currency.Trim().ToUpperInvariant();
    }
}
