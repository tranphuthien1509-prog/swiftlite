using Microsoft.EntityFrameworkCore;
using SwiftLite.Payment.Infrastructure.Messaging.Entities;

namespace SwiftLite.Payment.Infrastructure.Persistence.Repositories;

public class OutboxRepository
{
    private readonly PaymentDbContext _context;

    public OutboxRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(OutboxMessage message)
    {
        await _context.OutboxMessages.AddAsync(message);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingMessagesAsync(
        int limit = 100)
    {
        return await _context.OutboxMessages
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.OccurredAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task UpdateAsync(OutboxMessage message)
    {
        _context.OutboxMessages.Update(message);
        await _context.SaveChangesAsync();
    }
}