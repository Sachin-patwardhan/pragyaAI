public sealed record ConnectionStatusDto
{
    public bool IsSuccessful { get; init; }

    public string Message { get; init; } = string.Empty;

    public DateTime CheckedAtUtc { get; init; }
}