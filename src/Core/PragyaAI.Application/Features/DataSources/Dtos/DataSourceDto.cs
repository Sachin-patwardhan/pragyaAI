using PragyaAI.Domain.DataSources;
public sealed record DataSourceDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public DataSourceType Type { get; init; }

    public AuthenticationType AuthenticationType { get; init; }

    public bool IsEnabled { get; init; }

    public DateTime CreatedOnUtc { get; init; }

    public DateTime? ModifiedOnUtc { get; init; }
}