using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Domain.Entities;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;

namespace SwiftLite.Payment.Infrastructure.Gateways;

public class MockPaymentGateway : IPaymentGateway
{
    public Task<bool> ChargeAsync(PaymentEntity payment)
    {
        // Simulate a successful payment
        return Task.FromResult(true);
    }

    public Task<bool> RefundAsync(PaymentEntity payment, Refund refund)
    {
        // Simulate a successful refund
        return Task.FromResult(true);
    }
}