
using SwiftLite.Payment.Domain.Entities;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;

namespace SwiftLite.Payment.Application.Interfaces;

public interface IPaymentGateway
{
    Task<bool> ChargeAsync(PaymentEntity payment);

    Task<bool> RefundAsync(PaymentEntity payment, Refund refund);
}
