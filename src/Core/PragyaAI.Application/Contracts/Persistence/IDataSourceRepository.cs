using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Persistence;

public interface IDataSourceRepository
{
    Task<DataSource?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(DataSource dataSource, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
