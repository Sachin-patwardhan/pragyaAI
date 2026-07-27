namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a foreign key relationship between two SQL Server tables.
/// </summary>
public sealed class SqlForeignKey
{
    public SqlForeignKey(
        string name,
        string parentSchema,
        string parentTable,
        string column,
        string referencedSchema,
        string referencedTable,
        string referencedColumn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(parentSchema);
        ArgumentException.ThrowIfNullOrWhiteSpace(parentTable);
        ArgumentException.ThrowIfNullOrWhiteSpace(column);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedSchema);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedTable);
        ArgumentException.ThrowIfNullOrWhiteSpace(referencedColumn);

        Name = name;
        ParentSchema = parentSchema;
        ParentTable = parentTable;
        Column = column;
        ReferencedSchema = referencedSchema;
        ReferencedTable = referencedTable;
        ReferencedColumn = referencedColumn;
    }

    public string Name { get; }

    /// <summary>
    /// Schema containing the foreign key.
    /// </summary>
    public string ParentSchema { get; }

    /// <summary>
    /// Table containing the foreign key.
    /// </summary>
    public string ParentTable { get; }

    /// <summary>
    /// Foreign key column.
    /// </summary>
    public string Column { get; }

    /// <summary>
    /// Referenced schema.
    /// </summary>
    public string ReferencedSchema { get; }

    /// <summary>
    /// Referenced table.
    /// </summary>
    public string ReferencedTable { get; }

    /// <summary>
    /// Referenced column.
    /// </summary>
    public string ReferencedColumn { get; }
}