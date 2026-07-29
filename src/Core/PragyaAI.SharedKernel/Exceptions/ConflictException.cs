namespace PragyaAI.SharedKernel.Exceptions;

/// <summary>
/// Represents a conflict with existing domain data.
/// </summary>
public sealed class ConflictException : DomainException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}