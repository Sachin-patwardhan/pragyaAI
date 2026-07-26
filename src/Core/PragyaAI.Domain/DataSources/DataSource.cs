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

        if (type == DataSourceType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(type), "A valid data source type is required.");
        }

        Id = id;
        Name = ValidateName(name);
        Type = type;
        AuthenticationType = ValidateAuthenticationType(authenticationType);
        IsEnabled = isEnabled;
        ConnectionString = NormalizeOptionalValue(connectionString);
        Description = NormalizeOptionalValue(description);
        CreatedOnUtc = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public DataSourceType Type { get; }

    public AuthenticationType AuthenticationType { get; private set; }

    public bool IsEnabled { get; private set; }

    public string? ConnectionString { get; private set; }

    public string? Description { get; private set; }

    public DateTime CreatedOnUtc { get; }

    public DateTime? ModifiedOnUtc { get; private set; }

    public void Activate()
    {
        IsEnabled = true;
        ModifiedOnUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsEnabled = false;
        ModifiedOnUtc = DateTime.UtcNow;
    }

    public void Update(
        string name,
        AuthenticationType authenticationType,
        string? connectionString,
        string? description)
    {
        Name = ValidateName(name);
        AuthenticationType = ValidateAuthenticationType(authenticationType);
        ConnectionString = NormalizeOptionalValue(connectionString);
        Description = NormalizeOptionalValue(description);
        ModifiedOnUtc = DateTime.UtcNow;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Data source name is required.", nameof(name));
        }

        return name.Trim();
    }

    private static AuthenticationType ValidateAuthenticationType(
        AuthenticationType authenticationType)
    {
        if (authenticationType == AuthenticationType.Unknown)
        {
            throw new ArgumentOutOfRangeException(
                nameof(authenticationType),
                "A valid authentication type is required.");
        }

        return authenticationType;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}