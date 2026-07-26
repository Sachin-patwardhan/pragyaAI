namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a SQL Server database schema.
/// </summary>
public sealed class SqlSchema
{
    public SqlSchema(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name;
        Tables = new List<SqlTable>();
    }

    /// <summary>
    /// Schema name (dbo, Sales, Production, etc.)
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Tables that belong to this schema.
    /// </summary>
    public IList<SqlTable> Tables { get; }
}