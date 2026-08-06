namespace PragyaAI.Application.Common.Exceptions;

/// <summary>
/// Thrown when the authenticated user lacks permission.
/// </summary>
public sealed class ForbiddenException : Exception
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}