using Microsoft.Data.SqlClient;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Infrastructure.Connectors.SqlServer.Factories;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Readers;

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

    public async Task<Models.SqlDatabaseMetadata> ReadAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await _connectionFactory.CreateOpenConnectionAsync(
                settings,
                cancellationToken);

        var metadata = new Models.SqlDatabaseMetadata();

        metadata.Schemas.AddRange(
            await ReadSchemasAsync(
                connection,
                cancellationToken));

        return metadata;
    }

    private async Task<IReadOnlyList<Models.SqlSchema>> ReadSchemasAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load("Schemas.sql");

        var schemas = new List<Models.SqlSchema>();

        await using var command =
            new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            schemas.Add(
                new Models.SqlSchema(
                    reader.GetString(
                        reader.GetOrdinal("name"))));
        }

        return schemas;
    }
}