using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Queries.GetAll;

public sealed class GetAllDataSourcesHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;

    public GetAllDataSourcesHandler(IDataSourceRepository dataSourceRepository)
    {
        _dataSourceRepository = dataSourceRepository;
    }

    public async Task<IReadOnlyList<DataSourceDto>> HandleAsync(
        GetAllDataSourcesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var dataSources = await _dataSourceRepository
            .GetAllAsync(cancellationToken)
            .ConfigureAwait(false);

        return dataSources
            .Select(static dataSource => new DataSourceDto
            {
                Id = dataSource.Id,
                Name = dataSource.Name,
                Type = dataSource.Type,
                AuthenticationType = dataSource.AuthenticationType,
                IsEnabled = dataSource.IsEnabled,
                CreatedOnUtc = DateTime.MinValue,
                ModifiedOnUtc = null
            })
            .ToList();
    }
}