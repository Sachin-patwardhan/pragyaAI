using PragyaAI.Application.Common.Pagination;
using PragyaAI.Domain.Tenants;

namespace PragyaAI.Application.Contracts.Persistence;

public interface ITenantRepository
{
    Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Tenant>> GetPagedAsync(
    PagedRequest request,
    CancellationToken cancellationToken = default);

    Task UpdateAsync(
    Tenant tenant,
    CancellationToken cancellationToken = default);
}