
using SwiftLite.Payment.Domain.Entities;

namespace SwiftLite.Payment.Domain.Interfaces;

public interface ILedgerRepository
{
    Task<IReadOnlyList<LedgerEntry>> GetByPaymentIdAsync(Guid paymentId);

    Task AddAsync(LedgerEntry entry);

    Task AddRangeAsync(IEnumerable<LedgerEntry> entries);
}
