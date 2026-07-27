namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents the complete metadata of a SQL Server database.
/// </summary>
public sealed class SqlDatabaseMetadata
{
    public List<SqlSchema> Schemas { get; } = [];

    public List<SqlTable> Tables { get; } = [];

    public List<SqlColumn> Columns { get; } = [];

    public List<SqlForeignKey> ForeignKeys { get; } = [];

    public List<SqlProcedure> Procedures { get; } = [];

}