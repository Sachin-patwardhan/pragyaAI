using System.Reflection;

namespace PragyaAI.Infrastructure.Connectors.SqlServer;

public sealed class SqlQueryLoader
{
    private static readonly Assembly Assembly =
        typeof(SqlQueryLoader).Assembly;

    public string Load(string scriptName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scriptName);

        var resourceName = Assembly
            .GetManifestResourceNames()
            .FirstOrDefault(name =>
                name.EndsWith(scriptName, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            throw new InvalidOperationException(
                $"Embedded SQL script '{scriptName}' was not found.");
        }

        using var stream = Assembly.GetManifestResourceStream(resourceName)!;

        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}