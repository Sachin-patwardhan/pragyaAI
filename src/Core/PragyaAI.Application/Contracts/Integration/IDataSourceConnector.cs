using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Integration;

public interface IDataSourceConnector
{
    DataSourceType Type { get; }

    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object?>> ValidateConnectionSettingsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object?>> TestConnectionAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<IReadOnlyDictionary<string, object?>>> DiscoverMetadataAsync(
        CancellationToken cancellationToken = default);
}
