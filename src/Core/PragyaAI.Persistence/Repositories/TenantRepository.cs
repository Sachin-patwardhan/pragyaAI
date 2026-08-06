using Microsoft.EntityFrameworkCore;
using PragyaAI.Application.Common.Pagination;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.Persistence.Contexts;
using PragyaAI.Persistence.Extensions;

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

    public async Task<PagedResult<Tenant>> GetPagedAsync(
    PagedRequest request,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var query = _context.Tenants
            .AsNoTracking()
            .ApplySearch(request.SearchTerm)
            .ApplySorting(
                request.SortColumn,
                request.Descending);

        var totalCount = await query.CountAsync(cancellationToken);

        if (totalCount == 0)
        {
            return PagedResult<Tenant>.Empty(
                request.PageNumber,
                request.PageSize);
        }

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Tenant>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public Task UpdateAsync(
    Tenant tenant,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tenant);

        _context.Tenants.Update(tenant);

        return Task.CompletedTask;
    }


}