namespace PragyaAI.Api.Common.Responses;

/// <summary>
/// Represents a standardized API error response.
/// </summary>
public sealed class ApiError
{
    public required string Title { get; init; }

    public required int Status { get; init; }

    public string? Detail { get; init; }

    public string? TraceId { get; init; }

    public IDictionary<string, string[]>? Errors { get; init; }
}