using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Persistence.Contexts;
using PragyaAI.Persistence.Repositories;
using PragyaAI.Persistence.Services;

namespace PragyaAI.Persistence.DependencyInjection;

/// <summary>
/// Registers all persistence layer services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Persistence layer.
    /// </summary>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("PragyaAI");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'PragyaAI' was not found.");
        }

        services.AddDbContext<PragyaDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(
                        typeof(PragyaDbContext).Assembly.FullName);

                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });
        });

        // Repositories
        services.AddScoped<IDataSourceRepository, DataSourceRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}