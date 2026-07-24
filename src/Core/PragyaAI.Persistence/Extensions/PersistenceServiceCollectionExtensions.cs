using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Persistence.Contexts;
using PragyaAI.Persistence.Repositories;

namespace PragyaAI.Persistence.Extensions;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<PragyaDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IDataSourceRepository, DataSourceRepository>();

        return services;
    }
}
