
using SwiftLite.Payment.Application.DTOs;
using SwiftLite.Payment.Domain.Entities;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;

namespace SwiftLite.Payment.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentEntity> CreatePaymentAsync(CreatePaymentRequest request);

    Task<PaymentEntity?> GetPaymentByIdAsync(Guid id);

    Task<Refund> CreateRefundAsync(Guid paymentId, CreateRefundRequest request);
}
