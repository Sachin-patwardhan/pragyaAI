namespace PragyaAI.Application.Common.Exceptions;

/// <summary>
/// Thrown when authentication is required.
/// </summary>
public sealed class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}