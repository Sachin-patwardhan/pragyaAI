using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Integration;

public interface IDataSourceConnector
{
    DataSourceProvider Provider { get; }

    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
}
