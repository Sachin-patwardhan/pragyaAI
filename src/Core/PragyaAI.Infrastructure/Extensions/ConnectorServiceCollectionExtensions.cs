using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Infrastructure.Connectors;
using PragyaAI.Infrastructure.Connectors.SqlServer;
using PragyaAI.Infrastructure.Connectors.SqlServer.Builders;
using PragyaAI.Infrastructure.Connectors.SqlServer.Connectors;
using PragyaAI.Infrastructure.Connectors.SqlServer.Factories;
using PragyaAI.Infrastructure.Connectors.SqlServer.Readers;

namespace PragyaAI.Infrastructure.Extensions;

public static class ConnectorServiceCollectionExtensions
{
    public static IServiceCollection AddConnectorFramework(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Infrastructure services
        services.AddSingleton<SqlQueryLoader>();
        services.AddSingleton<SqlServerConnectionStringBuilder>();

        services.AddScoped<SqlServerConnectionFactory>();
        services.AddScoped<SqlServerMetadataReader>();

        // Connectors
        services.AddScoped<IDataSourceConnector, NullDataSourceConnector>();
        services.AddScoped<IDataSourceConnector, SqlServerDataSourceConnector>();

        // Factory
        services.AddScoped<IDataSourceConnectorFactory, DataSourceConnectorFactory>();

        return services;
    }
}