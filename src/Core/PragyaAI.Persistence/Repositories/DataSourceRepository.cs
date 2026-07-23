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

    public Task<DataSource?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _dbContext.DataSources
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<DataSource>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var dataSources = await _dbContext.DataSources
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return dataSources;
    }

    public async Task AddAsync(DataSource dataSource, CancellationToken cancellationToken = default)
    {
        await _dbContext.DataSources.AddAsync(dataSource, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(DataSource dataSource, CancellationToken cancellationToken = default)
    {
        _dbContext.DataSources.Update(dataSource);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dataSource = await _dbContext.DataSources
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);

        if (dataSource is null)
        {
            return;
        }

        _dbContext.DataSources.Remove(dataSource);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _dbContext.DataSources.AnyAsync(x => x.Name == name, cancellationToken);
    }
}
