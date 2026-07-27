namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents the complete metadata of a SQL Server database.
/// </summary>
public sealed class SqlDatabaseMetadata
{
    public List<SqlSchema> Schemas { get; } = [];

    public IList<SqlTable> Tables { get; } = new List<SqlTable>();

    public IList<SqlColumn> Columns { get; } = new List<SqlColumn>();

    public IList<SqlForeignKey> ForeignKeys { get; } = new List<SqlForeignKey>();
}