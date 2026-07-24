using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Infrastructure.Connectors;

public sealed class NullDataSourceConnector : IDataSourceConnector
{
    public DataSourceType Type => DataSourceType.Unknown;

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("No connector is available for the requested data source type.");
    }

    public Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("No connector is available for the requested data source type.");
    }

    public Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("No connector is available for the requested data source type.");
    }

    public Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("No connector is available for the requested data source type.");
    }
}
