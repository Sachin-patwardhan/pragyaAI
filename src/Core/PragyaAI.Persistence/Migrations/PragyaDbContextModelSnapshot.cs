using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PragyaAI.Domain.DataSources;
using PragyaAI.Persistence.Contexts;

#nullable disable

namespace PragyaAI.Persistence.Migrations;

[DbContext(typeof(PragyaDbContext))]
public partial class PragyaDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity<DataSource>(b =>
        {
            b.ToTable("DataSources");

            b.HasKey(x => x.Id);

            b.HasIndex(x => x.Name)
                .IsUnique();

            b.Property(x => x.Id)
                .ValueGeneratedNever();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            b.Property(x => x.Type)
                .IsRequired();

            b.Property(x => x.AuthenticationType)
                .IsRequired();

            b.Property(x => x.IsEnabled)
                .IsRequired()
                .HasDefaultValue(true);

            b.Property(x => x.ConnectionString)
                .HasMaxLength(4000);

            b.Property(x => x.Description)
                .HasMaxLength(1000);
        });
    }
}
