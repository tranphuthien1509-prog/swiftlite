using SwiftLite.Payment.Domain.Entities;

namespace SwiftLite.Payment.Domain.Interfaces;

public interface IRefundRepository
{
    Task<Refund?> GetByIdAsync(Guid id);

    Task<Refund?> GetByIdempotencyKeyAsync(string idempotencyKey);

    Task<IReadOnlyList<Refund>> GetByPaymentIdAsync(Guid paymentId);

    Task AddAsync(Refund refund);

    Task UpdateAsync(Refund refund);
}