using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Connectors;

public sealed class SqlServerDataSourceConnector : IDataSourceConnector
{
    public DataSourceType Type => DataSourceType.SqlServer;

    public Task<bool> CanConnectAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server connectivity is not implemented yet.");
    }

    public Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server validation is not implemented yet.");
    }

    public Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server test connection is not implemented yet.");
    }

    public Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("SQL Server metadata discovery is not implemented yet.");
    }
}