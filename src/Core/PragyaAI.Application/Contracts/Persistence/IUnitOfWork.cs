namespace PragyaAI.Application.Contracts.Persistence;

/// <summary>
/// Represents a unit of work for coordinating persistence operations.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}