using PragyaAI.SharedKernel;

namespace PragyaAI.Domain.Metadata.Entities;

public sealed class DatabaseMetadata : Entity<Guid>
{
    private readonly List<SchemaMetadata> _schemas = new();

    private DatabaseMetadata()
    {
        // Required by ORM/Serialization
    }

    public DatabaseMetadata(
        string name,
        string? version = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Version = version;
        CreatedOnUtc = DateTime.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;

    public string? Version { get; private set; }

    public DateTime CreatedOnUtc { get; private set; }

    public IReadOnlyCollection<SchemaMetadata> Schemas => _schemas.AsReadOnly();

    public void AddSchema(SchemaMetadata schema)
    {
        ArgumentNullException.ThrowIfNull(schema);

        if (_schemas.Any(s =>
            s.Name.Equals(schema.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        _schemas.Add(schema);
    }
}