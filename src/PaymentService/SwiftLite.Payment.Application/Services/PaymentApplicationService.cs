
using SwiftLite.Payment.Application.DTOs;
using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Domain.Entities;
using SwiftLite.Payment.Domain.Enums;
using SwiftLite.Payment.Domain.Interfaces;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;
using SwiftLite.Payment.Application.Contracts;

namespace SwiftLite.Payment.Application.Services;

public class PaymentApplicationService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IRefundRepository _refundRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IOutboxService _outboxService;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentApplicationService(
        IPaymentRepository paymentRepository,
        IRefundRepository refundRepository,
        ILedgerRepository ledgerRepository,
        IPaymentGateway paymentGateway,
        IOutboxService outboxService,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _refundRepository = refundRepository;
        _ledgerRepository = ledgerRepository;
        _paymentGateway = paymentGateway;
        _outboxService = outboxService;
        _unitOfWork = unitOfWork;
    }

    // CREATE PAYMENT
    public async Task<PaymentEntity> CreatePaymentAsync(
        CreatePaymentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            throw new ArgumentException("Idempotency key is required.");

        var normalizedKey = request.IdempotencyKey.Trim();

        var existingPayment =
            await _paymentRepository.GetByIdempotencyKeyAsync(normalizedKey);

        if (existingPayment is not null)
        {
            if (existingPayment.TripId != request.TripId ||
                existingPayment.Amount != request.Amount ||
                existingPayment.Currency != request.Currency.Trim().ToUpperInvariant())
            {
                throw new InvalidOperationException(
                    "Idempotency key was already used with different payment data.");
            }

            return existingPayment;
        }

        var payment = new PaymentEntity(
            request.TripId,
            request.Amount,
            normalizedKey,
            request.Currency,
            request.PaymentToken);

        await _paymentRepository.AddAsync(payment);

        payment.MarkAsProcessing();
        await _paymentRepository.UpdateAsync(payment);

        bool isSuccessful;

        try
        {
            isSuccessful = await _paymentGateway.ChargeAsync(payment);
        }
        catch
        {
            payment.MarkAsFailed();
            await _paymentRepository.UpdateAsync(payment);
            throw;
        }

        if (!isSuccessful)
        {
            payment.MarkAsFailed();
            await _paymentRepository.UpdateAsync(payment);
            return payment;
        }

        // Payment + Ledger + Outbox trong cùng transaction
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            payment.MarkAsSucceeded();
            await _paymentRepository.UpdateAsync(payment);

            var ledgerEntries = new List<LedgerEntry>
            {
                new(
                    payment.Id,
                    LedgerEntryType.Debit,
                    payment.Amount,
                    "Record payment received"),

                new(
                    payment.Id,
                    LedgerEntryType.Credit,
                    payment.Amount,
                    "Record payment clearing")
            };

            await _ledgerRepository.AddRangeAsync(ledgerEntries);

            var paymentEvent = new PaymentSucceededEvent
            {
                PaymentId = payment.Id,
                TripId = payment.TripId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                OccurredAt = DateTime.UtcNow
            };

            await _outboxService.SaveAsync(
                "payment.succeeded",
                paymentEvent);
        });

        return payment;
    }

    // GET PAYMENT
    public async Task<PaymentEntity?> GetPaymentByIdAsync(Guid id)
    {
        return await _paymentRepository.GetByIdAsync(id);
    }

    // CREATE REFUND
    public async Task<Refund> CreateRefundAsync(
        Guid paymentId,
        CreateRefundRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            throw new ArgumentException(
                "Refund idempotency key is required.");

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException(
                "Refund reason is required.");

        if (request.Amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(request.Amount));

        var normalizedKey = request.IdempotencyKey.Trim();
        var normalizedReason = request.Reason.Trim();

        // 1. Check refund idempotency
        var existingRefund =
            await _refundRepository.GetByIdempotencyKeyAsync(normalizedKey);

        if (existingRefund is not null)
        {
            if (existingRefund.PaymentId != paymentId ||
                existingRefund.Amount != request.Amount ||
                existingRefund.Reason != normalizedReason)
            {
                throw new InvalidOperationException(
                    "Idempotency key was already used with different refund data.");
            }

            return existingRefund;
        }

        // 2. Find payment
        var payment = await _paymentRepository.GetByIdAsync(paymentId);

        if (payment is null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status != PaymentStatus.Succeeded)
            throw new InvalidOperationException(
                "Only successful payments can be refunded.");

        // 3. Check refundable amount
        var existingRefunds =
            await _refundRepository.GetByPaymentIdAsync(paymentId);

        var totalRefunded = existingRefunds
            .Where(r =>
                r.Status == RefundStatus.Succeeded ||
                r.Status == RefundStatus.Processing)
            .Sum(r => r.Amount);

        if (totalRefunded + request.Amount > payment.Amount)
            throw new InvalidOperationException(
                "Refund amount exceeds the remaining refundable amount.");

        // 4. Create refund
        var refund = new Refund(
            paymentId,
            request.Amount,
            normalizedReason,
            normalizedKey);

        await _refundRepository.AddAsync(refund);

        refund.MarkAsProcessing();
        await _refundRepository.UpdateAsync(refund);

        // 5. Call payment gateway
        bool isSuccessful;

        try
        {
            isSuccessful =
                await _paymentGateway.RefundAsync(payment, refund);
        }
        catch
        {
            refund.MarkAsFailed();
            await _refundRepository.UpdateAsync(refund);
            throw;
        }

        // 6. Gateway failed: do not create ledger entries
        if (!isSuccessful)
        {
            refund.MarkAsFailed();
            await _refundRepository.UpdateAsync(refund);

            return refund;
        }

        // 7. Gateway succeeded: Refund + Ledger transaction
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            refund.MarkAsSucceeded();

            await _refundRepository.UpdateAsync(refund);

            var ledgerEntries = new List<LedgerEntry>
            {
                new(
                    payment.Id,
                    LedgerEntryType.Credit,
                    refund.Amount,
                    "Record refund issued"),

                new(
                    payment.Id,
                    LedgerEntryType.Debit,
                    refund.Amount,
                    "Record refund clearing")
            };

            await _ledgerRepository.AddRangeAsync(ledgerEntries);
        });

        return refund;
    }
}
