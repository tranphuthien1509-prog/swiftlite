using Microsoft.EntityFrameworkCore;
using SwiftLite.Payment.Domain.Entities;
using SwiftLite.Payment.Domain.Interfaces;
using SwiftLite.Payment.Infrastructure.Persistence;

namespace SwiftLite.Payment.Infrastructure.Repositories;

public class RefundRepository : IRefundRepository
{
    private readonly PaymentDbContext _context;

    public RefundRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task<Refund?> GetByIdAsync(Guid id)
    {
        return await _context.Refunds
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Refund?> GetByIdempotencyKeyAsync(string idempotencyKey)
    {
        return await _context.Refunds
            .FirstOrDefaultAsync(r => r.IdempotencyKey == idempotencyKey);
    }

    public async Task<IReadOnlyList<Refund>> GetByPaymentIdAsync(Guid paymentId)
    {
        return await _context.Refunds
            .Where(r => r.PaymentId == paymentId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Refund refund)
    {
        await _context.Refunds.AddAsync(refund);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Refund refund)
    {
        _context.Refunds.Update(refund);
        await _context.SaveChangesAsync();
    }
}