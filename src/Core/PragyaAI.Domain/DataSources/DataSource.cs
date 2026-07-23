namespace PragyaAI.Domain.DataSources;

public sealed class DataSource
{
    public DataSource(
        Guid id,
        string name,
        DataSourceProvider provider,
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

        if (provider == DataSourceProvider.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(provider), "A valid data source provider is required.");
        }

        if (authenticationType == AuthenticationType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(authenticationType), "A valid authentication type is required.");
        }

        Id = id;
        Name = name.Trim();
        Provider = provider;
        AuthenticationType = authenticationType;
        ConnectionString = NormalizeOptionalValue(connectionString);
        Description = NormalizeOptionalValue(description);
    }

    public Guid Id { get; }

    public string Name { get; }

    public DataSourceProvider Provider { get; }

    public AuthenticationType AuthenticationType { get; }

    public string? ConnectionString { get; }

    public string? Description { get; }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
