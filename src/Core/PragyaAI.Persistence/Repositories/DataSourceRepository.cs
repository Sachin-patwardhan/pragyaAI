using Microsoft.EntityFrameworkCore;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.DataSources;
using PragyaAI.Persistence.Contexts;

namespace PragyaAI.Persistence.Repositories;

public sealed class DataSourceRepository : IDataSourceRepository
{
    private readonly PragyaDbContext _dbContext;

    public DataSourceRepository(PragyaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<DataSource?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.DataSources
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(DataSource dataSource, CancellationToken cancellationToken = default)
    {
        await _dbContext.DataSources.AddAsync(dataSource, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _dbContext.DataSources.AnyAsync(x => x.Name == name, cancellationToken);
    }
}
