using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PragyaAI.Infrastructure.Extensions;

/// <summary>
/// Registers all Infrastructure services.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Connector Framework
        services.AddConnectorFramework();

        // Future registrations
        //
        // services.AddOpenAI(...)
        // services.AddVectorDatabase(...)
        // services.AddEmbeddingServices(...)
        // services.AddBlobStorage(...)
        // services.AddEmail(...)
        // services.AddBackgroundJobs(...)

        return services;
    }
}