using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Persistence.Contexts;

namespace PragyaAI.Persistence.Services;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly PragyaDbContext _context;

    public UnitOfWork(PragyaDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}