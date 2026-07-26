namespace PragyaAI.Infrastructure.Connectors.SqlServer.Models;

/// <summary>
/// Represents a SQL Server table column.
/// </summary>
public sealed class SqlColumn
{
    public SqlColumn(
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
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataType);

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
    public bool IsPrimaryKey { get; }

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