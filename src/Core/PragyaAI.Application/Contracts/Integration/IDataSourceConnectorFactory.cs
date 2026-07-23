using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Contracts.Integration;

public interface IDataSourceConnectorFactory
{
    IDataSourceConnector Create(DataSourceProvider provider);
}
