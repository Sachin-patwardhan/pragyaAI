namespace PragyaAI.Domain.Metadata.Entities;

public sealed class SchemaMetadata
{
    private readonly List<TableMetadata> _tables = new();

    private SchemaMetadata()
    {
        // Required by ORM/Serialization
    }

    public SchemaMetadata(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }

    public string Name { get; private set; }

    public IReadOnlyCollection<TableMetadata> Tables => _tables.AsReadOnly();

    public void AddTable(TableMetadata table)
    {
        ArgumentNullException.ThrowIfNull(table);

        if (_tables.Any(t =>
            t.Name.Equals(table.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        _tables.Add(table);
    }
}