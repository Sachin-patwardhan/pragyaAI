using Microsoft.EntityFrameworkCore;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Persistence.Contexts;

public sealed class PragyaDbContext : DbContext
{
    public PragyaDbContext(DbContextOptions<PragyaDbContext> options)
        : base(options)
    {
    }

    public DbSet<DataSource> DataSources => Set<DataSource>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PragyaDbContext).Assembly);
    }
}
