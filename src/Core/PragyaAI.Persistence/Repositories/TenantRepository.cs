using Microsoft.EntityFrameworkCore;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.Persistence.Contexts;

namespace PragyaAI.Persistence.Repositories;

/// <summary>
/// Repository implementation for the <see cref="Tenant"/> aggregate.
/// </summary>
public sealed class TenantRepository : ITenantRepository
{
    private readonly PragyaDbContext _context;

    public TenantRepository(PragyaDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        return await _context.Tenants
            .AnyAsync(
                t => t.Code == code,
                cancellationToken);
    }

    public async Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(
                t => t.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tenant);

        await _context.Tenants.AddAsync(
            tenant,
            cancellationToken);
    }

    
}