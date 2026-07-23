namespace PragyaAI.Domain.DataSources;

public sealed class DataSource
{
    public DataSource(
        Guid id,
        string name,
        DataSourceType type,
        AuthenticationType authenticationType,
        string? connectionString = null,
        string? description = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Data source id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Data source name is required.", nameof(name));
        }

        if (type == DataSourceType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(type), "A valid data source type is required.");
        }

        if (authenticationType == AuthenticationType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(authenticationType), "A valid authentication type is required.");
        }

        Id = id;
        Name = name.Trim();
        Type = type;
        AuthenticationType = authenticationType;
        ConnectionString = NormalizeOptionalValue(connectionString);
        Description = NormalizeOptionalValue(description);
    }

    public DataSource(
        Guid id,
        string name,
        DataSourceProvider provider,
        AuthenticationType authenticationType,
        string? connectionString = null,
        string? description = null)
        : this(id, name, (DataSourceType)provider, authenticationType, connectionString, description)
    {
    }

    public Guid Id { get; }

    public string Name { get; }

    public DataSourceType Type { get; }

    public DataSourceProvider Provider => (DataSourceProvider)Type;

    public AuthenticationType AuthenticationType { get; }

    public string? ConnectionString { get; }

    public string? Description { get; }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

}
