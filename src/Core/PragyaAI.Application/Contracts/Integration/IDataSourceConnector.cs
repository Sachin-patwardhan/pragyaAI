using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Integration;

public interface IDataSourceConnector
{
    DataSourceType Type { get; }

    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
}
