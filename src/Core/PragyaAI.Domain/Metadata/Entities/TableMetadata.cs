namespace PragyaAI.Domain.Metadata.Entities;

public sealed class TableMetadata
{
    private TableMetadata()
    {
        // Required by ORM/Serialization
    }

    public TableMetadata(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }

    public string Name { get; private set; } = string.Empty;
}