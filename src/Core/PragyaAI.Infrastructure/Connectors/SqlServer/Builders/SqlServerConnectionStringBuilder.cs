using Microsoft.Data.SqlClient;
using PragyaAI.Application.Contracts.Integration.Models;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Builders;

public sealed class SqlServerConnectionStringBuilder
{
    public string Build(ConnectionSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = settings.Server,
            InitialCatalog = settings.Database,

            IntegratedSecurity = true,
            Encrypt = true,
            TrustServerCertificate = true,
            ConnectTimeout = 30
        };

        return builder.ConnectionString;
    }
}