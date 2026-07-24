using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Persistence.Contexts;
using PragyaAI.Persistence.Repositories;

namespace PragyaAI.Persistence.DependencyInjection;

public static class PersistenceServiceCollectionExtensions
{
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
            options.UseSqlServer(connectionString));

        services.AddScoped<IDataSourceRepository, DataSourceRepository>();

        return services;
    }
}