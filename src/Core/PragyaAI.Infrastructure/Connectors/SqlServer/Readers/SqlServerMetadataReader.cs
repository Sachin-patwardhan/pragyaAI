using Microsoft.Data.SqlClient;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Infrastructure.Connectors.SqlServer.Factories;
using PragyaAI.Infrastructure.Connectors.SqlServer.Models;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Readers;

/// <summary>
/// Reads SQL Server metadata.
/// </summary>
public sealed class SqlServerMetadataReader
{
    private readonly SqlServerConnectionFactory _connectionFactory;
    private readonly SqlQueryLoader _queryLoader;

    public SqlServerMetadataReader(
        SqlServerConnectionFactory connectionFactory,
        SqlQueryLoader queryLoader)
    {
        _connectionFactory = connectionFactory;
        _queryLoader = queryLoader;
    }

    public async Task<IReadOnlyList<SqlSchema>> ReadSchemasAsync(
    ConnectionSettings settings,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var sql = _queryLoader.Load("Schemas.sql");

        var schemas = new List<SqlSchema>();

        await using var connection =
            await _connectionFactory.CreateOpenConnectionAsync(
                settings,
                cancellationToken);

        await using var command =
            new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            schemas.Add(
                new SqlSchema(
                    reader.GetString(
                        reader.GetOrdinal("name"))));
        }

        return schemas;
    }
}