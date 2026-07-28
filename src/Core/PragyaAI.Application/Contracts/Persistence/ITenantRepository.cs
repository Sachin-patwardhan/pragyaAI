using PragyaAI.Domain.Tenants;

namespace PragyaAI.Application.Contracts.Persistence;

/// <summary>
/// Defines persistence operations for tenants.
/// </summary>
public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Tenant?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tenant>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);
}