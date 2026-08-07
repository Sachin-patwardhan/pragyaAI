namespace PragyaAI.Persistence.Identity.Entities;

public sealed class RefreshToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Token { get; set; } = string.Empty;

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ExpiresOnUtc { get; set; }

    public DateTime? RevokedOnUtc { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public PragyaUser User { get; set; } = default!;
}