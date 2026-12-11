using System.Text.Json;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Infrastructure.Messaging.Entities;
using SwiftLite.TripService.Infrastructure.Persistence;

namespace SwiftLite.TripService.Infrastructure.Messaging;

public class OutboxService : IOutboxService
{
    private readonly TripDbContext _context;

    public OutboxService(TripDbContext context)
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
        // TripRepository sẽ lưu Trip và Outbox cùng lúc.
    }
}