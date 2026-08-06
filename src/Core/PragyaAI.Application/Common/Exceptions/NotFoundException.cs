namespace PragyaAI.Application.Common.Exceptions;

/// <summary>
/// Thrown when a requested resource cannot be found.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} ({key}) was not found.")
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }
}