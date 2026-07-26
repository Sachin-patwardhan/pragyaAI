namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a foreign key relationship between two SQL Server tables.
/// </summary>
public sealed class SqlForeignKey
{
    public SqlForeignKey(
        string name,
        string column,
        string referencedSchema,
        string referencedTable,
        string referencedColumn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(column);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedSchema);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedTable);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedColumn);

        Name = name;
        Column = column;
        ReferencedSchema = referencedSchema;
        ReferencedTable = referencedTable;
        ReferencedColumn = referencedColumn;
    }

    public string Name { get; }

    public string Column { get; }

    public string ReferencedSchema { get; }

    public string ReferencedTable { get; }

    public string ReferencedColumn { get; }
}