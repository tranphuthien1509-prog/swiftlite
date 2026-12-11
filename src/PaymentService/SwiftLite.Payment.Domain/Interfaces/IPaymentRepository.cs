
using System;
using System.Threading.Tasks;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;

namespace SwiftLite.Payment.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task<PaymentEntity?> GetByIdAsync(Guid id);

        Task<PaymentEntity?> GetByIdempotencyKeyAsync(
            string idempotencyKey);

        Task AddAsync(PaymentEntity payment);

        Task UpdateAsync(PaymentEntity payment);
    }
}
