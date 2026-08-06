namespace PragyaAI.Application.Common.Exceptions;

/// <summary>
/// Thrown when a resource already exists or a conflict occurs.
/// </summary>
public sealed class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }
}