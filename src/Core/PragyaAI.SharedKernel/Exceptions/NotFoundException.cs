namespace PragyaAI.SharedKernel.Exceptions;

/// <summary>
/// Represents an entity that could not be found.
/// </summary>
public sealed class NotFoundException : DomainException
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}