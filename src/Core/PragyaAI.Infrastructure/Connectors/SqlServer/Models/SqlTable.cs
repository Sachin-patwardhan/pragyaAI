namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a SQL Server table.
/// </summary>
public sealed class SqlTable
{
    public SqlTable(
        string schema,
        string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Schema = schema;
        Name = name;

        Columns = new List<SqlColumn>();
        ForeignKeys = new List<SqlForeignKey>();
    }

    /// <summary>
    /// Schema that owns the table.
    /// </summary>
    public string Schema { get; }

    /// <summary>
    /// Table name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Columns belonging to this table.
    /// </summary>
    public List<SqlColumn> Columns { get; } = [];

    /// <summary>
    /// Foreign keys defined on this table.
    /// </summary>
    public List<SqlForeignKey> ForeignKeys { get; } = [];

    /// <summary>
    /// Primary key column names.
    /// </summary>
    public List<string> PrimaryKeys { get; } = [];
}