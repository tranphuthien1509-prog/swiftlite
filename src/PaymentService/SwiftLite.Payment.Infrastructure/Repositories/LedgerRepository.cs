using Microsoft.EntityFrameworkCore;
using SwiftLite.Payment.Domain.Entities;
using SwiftLite.Payment.Domain.Interfaces;
using SwiftLite.Payment.Infrastructure.Persistence;

namespace SwiftLite.Payment.Infrastructure.Repositories;

public class LedgerRepository : ILedgerRepository
{
    private readonly PaymentDbContext _context;

    public LedgerRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LedgerEntry>> GetByPaymentIdAsync(
        Guid paymentId)
    {
        return await _context.LedgerEntries
            .Where(e => e.PaymentId == paymentId)
            .OrderBy(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(LedgerEntry entry)
    {
        await _context.LedgerEntries.AddAsync(entry);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<LedgerEntry> entries)
    {
        await _context.LedgerEntries.AddRangeAsync(entries);
        await _context.SaveChangesAsync();
    }
}