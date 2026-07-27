namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a SQL Server table column.
/// </summary>
public sealed class SqlColumn
{
    public SqlColumn(
    string schema,
    string table,
    string name,
    string dataType,
    bool isNullable,
    bool isPrimaryKey = false,
    bool isIdentity = false,
    int? maxLength = null,
    byte? precision = null,
    byte? scale = null,
    object? defaultValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataType);

        Schema = schema;
        Table = table;

        Name = name;
        DataType = dataType;
        IsNullable = isNullable;
        IsPrimaryKey = isPrimaryKey;
        IsIdentity = isIdentity;
        MaxLength = maxLength;
        Precision = precision;
        Scale = scale;
        DefaultValue = defaultValue;
    }
    public string Schema { get; }

    public string Table { get; }

    /// <summary>
    /// Column name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// SQL Server data type.
    /// Examples: int, nvarchar, datetime2, uniqueidentifier.
    /// </summary>
    public string DataType { get; }

    /// <summary>
    /// Indicates whether NULL values are allowed.
    /// </summary>
    public bool IsNullable { get; }

    /// <summary>
    /// Indicates whether this column is part of the primary key.
    /// </summary>
    public bool IsPrimaryKey { get; private set; }
    /// <summary>
    /// Marks the column as part of the table's primary key.
    /// </summary>
    public void MarkAsPrimaryKey()
    {
        IsPrimaryKey = true;
    }

    /// <summary>
    /// Indicates whether this is an IDENTITY column.
    /// </summary>
    public bool IsIdentity { get; }

    /// <summary>
    /// Maximum character length.
    /// Null for non-character data types.
    /// </summary>
    public int? MaxLength { get; }

    /// <summary>
    /// Numeric precision.
    /// </summary>
    public byte? Precision { get; }

    /// <summary>
    /// Numeric scale.
    /// </summary>
    public byte? Scale { get; }

    /// <summary>
    /// Default value defined for the column.
    /// </summary>
    public object? DefaultValue { get; }
}