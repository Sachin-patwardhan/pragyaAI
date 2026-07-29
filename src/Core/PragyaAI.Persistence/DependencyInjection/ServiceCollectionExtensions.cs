using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Persistence.Contexts;
using PragyaAI.Persistence.Repositories;
using PragyaAI.Persistence.Services;

namespace PragyaAI.Persistence.DependencyInjection;

public static class ServiceCollectionExtensions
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
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}