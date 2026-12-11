using Microsoft.EntityFrameworkCore;
using SwiftLite.Payment.Application.Interfaces;

namespace SwiftLite.Payment.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly PaymentDbContext _context;

    public UnitOfWork(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            await operation();

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
