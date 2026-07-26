using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Integration;

public interface IDataSourceConnector
{
    DataSourceType Type { get; }

    Task<bool> CanConnectAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default);
}