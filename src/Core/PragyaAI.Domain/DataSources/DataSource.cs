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
        Id = id;
        Name = name;
        Provider = provider;
        AuthenticationType = authenticationType;
        ConnectionString = connectionString;
        Description = description;
    }

    public Guid Id { get; }

    public string Name { get; }

    public DataSourceProvider Provider { get; }

    public AuthenticationType AuthenticationType { get; }

    public string? ConnectionString { get; }

    public string? Description { get; }
}
