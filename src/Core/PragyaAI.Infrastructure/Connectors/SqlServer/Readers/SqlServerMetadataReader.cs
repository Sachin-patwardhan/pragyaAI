using Microsoft.Data.SqlClient;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Infrastructure.Connectors.SqlServer.Factories;
using PragyaAI.Infrastructure.Connectors.SqlServer.Models;

namespace PragyaAI.Infrastructure.Connectors.SqlServer.Readers;

public sealed class SqlServerMetadataReader
{
    private const string SchemasSql = "Schemas.sql";
    private const string TablesSql = "Tables.sql";
    private const string ColumnsSql = "Columns.sql";
    private const string PrimaryKeysSql = "PrimaryKeys.sql";
    private const string ForeignKeysSql = "ForeignKeys.sql";
    private const string ProceduresSql = "Procedures.sql";

    private readonly SqlServerConnectionFactory _connectionFactory;
    private readonly SqlQueryLoader _queryLoader;

    public SqlServerMetadataReader(
    SqlServerConnectionFactory connectionFactory,
    SqlQueryLoader queryLoader)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        ArgumentNullException.ThrowIfNull(queryLoader);

        _connectionFactory = connectionFactory;
        _queryLoader = queryLoader;
    }

    public async Task<SqlDatabaseMetadata> ReadAsync(
        ConnectionSettings settings,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await _connectionFactory.CreateOpenConnectionAsync(
                settings,
                cancellationToken);

        var metadata = new SqlDatabaseMetadata();

        metadata.Schemas.AddRange(
            await ReadSchemasAsync(
                connection,
                cancellationToken));
        metadata.Tables.AddRange(
    await ReadTablesAsync(
        connection,
        cancellationToken));

        AttachTablesToSchemas(metadata);

        metadata.Columns.AddRange(
    await ReadColumnsAsync(
        connection,
        cancellationToken));

        AttachColumns(metadata);
        var primaryKeys = await ReadPrimaryKeysAsync(
    connection,
    cancellationToken);

        AttachPrimaryKeys(
            metadata,
            primaryKeys);

        metadata.ForeignKeys.AddRange(
        await ReadForeignKeysAsync(
            connection,
            cancellationToken));

        AttachForeignKeys(metadata);

        metadata.Procedures.AddRange(
        await ReadProceduresAsync(
            connection,
            cancellationToken));

        return metadata;
    }

    
    /// <summary>
    /// Attaches each discovered table to its corresponding schema.
    /// </summary>
    private static void AttachTablesToSchemas(
        SqlDatabaseMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);

        var schemaLookup = new Dictionary<string, SqlSchema>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var schema in metadata.Schemas)
        {
            schemaLookup[schema.Name] = schema;
        }

        foreach (var table in metadata.Tables)
        {
            if (schemaLookup.TryGetValue(table.Schema, out var schema))
            {
                schema.Tables.Add(table);
            }
        }
    }
    private async Task<IReadOnlyList< SqlSchema>> ReadSchemasAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(SchemasSql);

        var schemas = new List< SqlSchema>();

        await using var command =
            new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            schemas.Add(
                new  SqlSchema(
                    reader.GetString(
                        reader.GetOrdinal("name"))));
        }

        return schemas;
    }

    private async Task<IReadOnlyList<SqlTable>> ReadTablesAsync(
    SqlConnection connection,
    CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(TablesSql);

        var tables = new List<SqlTable>();

        await using var command = new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            tables.Add(
                new SqlTable(
                    reader.GetString(reader.GetOrdinal("SchemaName")),
                    reader.GetString(reader.GetOrdinal("TableName"))));
        }

        return tables;
    }

    private async Task<IReadOnlyList<SqlColumn>> ReadColumnsAsync(
    SqlConnection connection,
    CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(ColumnsSql);

        var columns = new List<SqlColumn>();

        await using var command =
            new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            columns.Add(
                new SqlColumn(
                    schema: reader.GetString(reader.GetOrdinal("SchemaName")),
                    table: reader.GetString(reader.GetOrdinal("TableName")),
                    name: reader.GetString(reader.GetOrdinal("ColumnName")),
                    dataType: reader.GetString(reader.GetOrdinal("DataType")),
                    isNullable: reader.GetBoolean(reader.GetOrdinal("is_nullable")),
                    isPrimaryKey: false,
                    isIdentity: reader.GetBoolean(reader.GetOrdinal("is_identity")),
                    maxLength: reader.IsDBNull(reader.GetOrdinal("max_length"))
                        ? null
                        : (int?)reader.GetInt16(reader.GetOrdinal("max_length")),
                    precision: reader.IsDBNull(reader.GetOrdinal("precision"))
                        ? null
                        : reader.GetByte(reader.GetOrdinal("precision")),
                    scale: reader.IsDBNull(reader.GetOrdinal("scale"))
                        ? null
                        : reader.GetByte(reader.GetOrdinal("scale")),
                    defaultValue: null));
        }

        return columns;
    }

    private static void AttachColumns(
    SqlDatabaseMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);

        var tableLookup = new Dictionary<string, SqlTable>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var table in metadata.Tables)
        {
            tableLookup[GetTableKey(table.Schema, table.Name)] = table;
        }

        foreach (var column in metadata.Columns)
        {
            if (tableLookup.TryGetValue(
                GetTableKey(column.Schema, column.Table),
                out var table))
            {
                table.Columns.Add(column);
            }
        }
    }

    private static string GetTableKey(
    string schema,
    string table)
    {
        return $"{schema}.{table}".ToUpperInvariant();
    }

    /// <summary>
    /// Marks primary key columns and updates the owning tables.
    /// </summary>
    private static void AttachPrimaryKeys(
        SqlDatabaseMetadata metadata,
        IReadOnlyList<(string Schema, string Table, string Column)> primaryKeys)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(primaryKeys);

        var tableLookup = new Dictionary<string, SqlTable>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var table in metadata.Tables)
        {
            tableLookup[GetTableKey(table.Schema, table.Name)] = table;
        }

        var columnLookup = new Dictionary<string, SqlColumn>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var column in metadata.Columns)
        {
            columnLookup[
                $"{column.Schema}.{column.Table}.{column.Name}".ToUpperInvariant()] = column;
        }

        foreach (var pk in primaryKeys)
        {
            var tableKey = GetTableKey(pk.Schema, pk.Table);

            if (tableLookup.TryGetValue(tableKey, out var table))
            {
                if (!table.PrimaryKeys.Contains(pk.Column))
                {
                    table.PrimaryKeys.Add(pk.Column);
                }
            }

            var columnKey =
                $"{pk.Schema}.{pk.Table}.{pk.Column}".ToUpperInvariant();

            if (columnLookup.TryGetValue(columnKey, out var column))
            {
                column.MarkAsPrimaryKey();
            }
        }
    }


    /// <summary>
    /// Reads all primary key columns from SQL Server.
    /// </summary>
    private async Task<IReadOnlyList<(string Schema, string Table, string Column)>> ReadPrimaryKeysAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(PrimaryKeysSql);

        var primaryKeys = new List<(string Schema, string Table, string Column)>();

        await using var command = new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        var schemaOrdinal = reader.GetOrdinal("SchemaName");
        var tableOrdinal = reader.GetOrdinal("TableName");
        var columnOrdinal = reader.GetOrdinal("ColumnName");

        while (await reader.ReadAsync(cancellationToken))
        {
            primaryKeys.Add((
                reader.GetString(schemaOrdinal),
                reader.GetString(tableOrdinal),
                reader.GetString(columnOrdinal)));
        }

        return primaryKeys;
    }

    /// <summary>
    /// Reads all foreign key relationships from SQL Server.
    /// </summary>
    private async Task<IReadOnlyList<SqlForeignKey>> ReadForeignKeysAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(ForeignKeysSql);

        var foreignKeys = new List<SqlForeignKey>();

        await using var command = new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        var fkNameOrdinal = reader.GetOrdinal("ForeignKeyName");
        var parentSchemaOrdinal = reader.GetOrdinal("ParentSchema");
        var parentTableOrdinal = reader.GetOrdinal("ParentTable");
        var parentColumnOrdinal = reader.GetOrdinal("ParentColumn");
        var referencedSchemaOrdinal = reader.GetOrdinal("ReferencedSchema");
        var referencedTableOrdinal = reader.GetOrdinal("ReferencedTable");
        var referencedColumnOrdinal = reader.GetOrdinal("ReferencedColumn");

        while (await reader.ReadAsync(cancellationToken))
        {
            foreignKeys.Add(
                new SqlForeignKey(
                    name: reader.GetString(fkNameOrdinal),
                    parentSchema: reader.GetString(parentSchemaOrdinal),
                    parentTable: reader.GetString(parentTableOrdinal),
                    column: reader.GetString(parentColumnOrdinal),
                    referencedSchema: reader.GetString(referencedSchemaOrdinal),
                    referencedTable: reader.GetString(referencedTableOrdinal),
                    referencedColumn: reader.GetString(referencedColumnOrdinal)));
        }

        return foreignKeys;
    }

    /// <summary>
    /// Attaches foreign keys to their parent tables.
    /// </summary>
    /// <summary>
    /// Attaches foreign keys to their owning tables.
    /// </summary>
    private static void AttachForeignKeys(
        SqlDatabaseMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);

        var tableLookup = new Dictionary<string, SqlTable>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var table in metadata.Tables)
        {
            tableLookup[GetTableKey(table.Schema, table.Name)] = table;
        }

        foreach (var foreignKey in metadata.ForeignKeys)
        {
            var key = GetTableKey(
                foreignKey.ParentSchema,
                foreignKey.ParentTable);

            if (tableLookup.TryGetValue(key, out var table))
            {
                table.ForeignKeys.Add(foreignKey);
            }
        }
    }

    /// <summary>
    /// Reads all user-defined stored procedures from SQL Server.
    /// </summary>
    private async Task<IReadOnlyList<SqlProcedure>> ReadProceduresAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var sql = _queryLoader.Load(ProceduresSql);

        var procedures = new List<SqlProcedure>();

        await using var command =
            new SqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        var schemaOrdinal = reader.GetOrdinal("SchemaName");
        var procedureOrdinal = reader.GetOrdinal("ProcedureName");
        var objectIdOrdinal = reader.GetOrdinal("object_id");

        while (await reader.ReadAsync(cancellationToken))
        {
            procedures.Add(
                new SqlProcedure(
                    schema: reader.GetString(schemaOrdinal),
                    name: reader.GetString(procedureOrdinal),
                    objectId: reader.GetInt32(objectIdOrdinal)));
        }

        return procedures;
    }
}