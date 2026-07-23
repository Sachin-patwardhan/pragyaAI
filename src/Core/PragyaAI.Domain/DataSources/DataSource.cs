namespace PragyaAI.Domain.DataSources;

public sealed class DataSource
{
    public DataSource(
        Guid id,
        string name,
        DataSourceType type,
        AuthenticationType authenticationType,
        bool isEnabled = true,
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
        IsEnabled = isEnabled;
        ConnectionString = NormalizeOptionalValue(connectionString);
        Description = NormalizeOptionalValue(description);
    }

    public Guid Id { get; }

    public string Name { get; }

    public DataSourceType Type { get; }

    public AuthenticationType AuthenticationType { get; }

    public bool IsEnabled { get; private set; }

    public string? ConnectionString { get; }

    public string? Description { get; }

    public void Activate()
    {
        IsEnabled = true;
    }

    public void Deactivate()
    {
        IsEnabled = false;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

}
