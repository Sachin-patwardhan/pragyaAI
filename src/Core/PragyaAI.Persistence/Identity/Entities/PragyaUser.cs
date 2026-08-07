using Microsoft.AspNetCore.Identity;

namespace PragyaAI.Persistence.Identity.Entities;

public sealed class PragyaUser : IdentityUser<Guid>
{
    public Guid TenantId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public string? Designation { get; set; }

    public string? TimeZone { get; set; }

    public string? Language { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginUtc { get; set; }
}