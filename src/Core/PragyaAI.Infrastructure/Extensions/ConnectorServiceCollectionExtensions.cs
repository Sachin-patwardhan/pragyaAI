using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Infrastructure.Connectors;
using PragyaAI.Infrastructure.Connectors.SqlServer.Connectors;

namespace PragyaAI.Infrastructure.Extensions;

public static class ConnectorServiceCollectionExtensions
{
    public static IServiceCollection AddConnectorFramework(this IServiceCollection services)
    {
        services.AddSingleton<IDataSourceConnector, NullDataSourceConnector>();
        services.AddSingleton<IDataSourceConnector, SqlServerDataSourceConnector>();
        services.AddSingleton<IDataSourceConnectorFactory, DataSourceConnectorFactory>();

        return services;
    }
}
