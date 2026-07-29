namespace PragyaAI.SharedKernel.Exceptions;

/// <summary>
/// Represents an exception thrown when a domain rule is violated.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }
}