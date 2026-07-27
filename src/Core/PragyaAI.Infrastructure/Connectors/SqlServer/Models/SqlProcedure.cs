namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a SQL Server stored procedure.
/// </summary>
public sealed class SqlProcedure
{
    public SqlProcedure(
        string schema,
        string name,
        int objectId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Schema = schema;
        Name = name;
        ObjectId = objectId;
    }

    /// <summary>
    /// Schema that owns the stored procedure.
    /// </summary>
    public string Schema { get; }

    /// <summary>
    /// Stored procedure name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// SQL Server object identifier.
    /// </summary>
    public int ObjectId { get; }
}