using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Infrastructure.Connectors;

public sealed class SqlServerDataSourceConnector : IDataSourceConnector
{
    public DataSourceType Type => DataSourceType.SqlServer;

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server connectivity is not implemented yet.");
    }

    public Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server connectivity is not implemented yet.");
    }

    public Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server connectivity is not implemented yet.");
    }

    public Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server connectivity is not implemented yet.");
    }
}
