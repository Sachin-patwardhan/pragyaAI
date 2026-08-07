using Microsoft.EntityFrameworkCore;
using PragyaAI.Domain.DataSources;
using PragyaAI.Domain.Tenants;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PragyaAI.Persistence.Identity.Entities;
namespace PragyaAI.Persistence.Contexts;

public sealed class PragyaDbContext : IdentityDbContext<
        PragyaUser,
        PragyaRole,
        Guid>
{
    public PragyaDbContext(DbContextOptions<PragyaDbContext> options)
        : base(options)
    {
    }

    public DbSet<DataSource> DataSources => Set<DataSource>();

    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PragyaDbContext).Assembly);
    }
}