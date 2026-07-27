using Microsoft.Data.SqlClient;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Infrastructure.Connectors.SqlServer.Builders;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Factories;

public sealed class SqlServerConnectionFactory
{
    private readonly SqlServerConnectionStringBuilder _connectionStringBuilder;

    public SqlServerConnectionFactory(
        SqlServerConnectionStringBuilder connectionStringBuilder)
    {
        _connectionStringBuilder = connectionStringBuilder
            ?? throw new ArgumentNullException(nameof(connectionStringBuilder));
    }

    public async Task<SqlConnection> CreateOpenConnectionAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var connectionString = _connectionStringBuilder.Build(settings);

        var connection = new SqlConnection(connectionString);

        await connection.OpenAsync(cancellationToken);

        return connection;
    }
}