using System.Text.Json;
using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Infrastructure.Messaging.Entities;
using SwiftLite.Payment.Infrastructure.Persistence;

namespace SwiftLite.Payment.Infrastructure.Messaging;

public class OutboxService : IOutboxService
{
    private readonly PaymentDbContext _context;

    public OutboxService(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync<T>(string type, T message)
    {
        var outboxMessage = new OutboxMessage
        {
            Type = type,
            Content = JsonSerializer.Serialize(message),
            OccurredAt = DateTime.UtcNow
        };

        await _context.OutboxMessages.AddAsync(outboxMessage);

        // Không gọi SaveChangesAsync tại đây.
        // UnitOfWork sẽ lưu chung với Payment và Ledger.
    }
}