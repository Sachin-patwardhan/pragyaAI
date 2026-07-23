using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Persistence;

public interface IDataSourceRepository
{
    Task AddAsync(DataSource dataSource, CancellationToken cancellationToken = default);

    Task UpdateAsync(DataSource dataSource, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<DataSource?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<DataSource?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DataSource>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
