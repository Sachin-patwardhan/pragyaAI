using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Infrastructure.Connectors;

public sealed class NullDataSourceConnector : IDataSourceConnector
{
    public DataSourceType Type => DataSourceType.Unknown;

    public Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyDictionary<string, object?> result =
            new Dictionary<string, object?>
            {
                ["IsValid"] = false,
                ["Message"] = "No connector is registered for this data source type."
            };

        return Task.FromResult(result);
    }

    public Task<bool> CanConnectAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }

    public Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyDictionary<string, object?> result =
            new Dictionary<string, object?>
            {
                ["Success"] = false,
                ["Message"] = "No connector is registered for this data source type."
            };

        return Task.FromResult(result);
    }

    public Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<IReadOnlyDictionary<string, object?>> result =
            Array.Empty<IReadOnlyDictionary<string, object?>>();

        return Task.FromResult(result);
    }
}