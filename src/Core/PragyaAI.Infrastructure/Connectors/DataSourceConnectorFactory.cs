using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Infrastructure.Connectors;

public sealed class DataSourceConnectorFactory : IDataSourceConnectorFactory
{
    private readonly IReadOnlyDictionary<DataSourceType, IDataSourceConnector> _connectors;
    private readonly IDataSourceConnector _nullConnector;

    public DataSourceConnectorFactory(IEnumerable<IDataSourceConnector> connectors)
    {
        var connectorList = connectors.ToList();

        _nullConnector = connectorList.Single(x => x.Type == DataSourceType.Unknown);
        _connectors = connectorList
            .Where(x => x.Type != DataSourceType.Unknown)
            .ToDictionary(x => x.Type);
    }

    public IDataSourceConnector Create(DataSourceType type)
    {
        return _connectors.TryGetValue(type, out var connector)
            ? connector
            : _nullConnector;
    }
}
