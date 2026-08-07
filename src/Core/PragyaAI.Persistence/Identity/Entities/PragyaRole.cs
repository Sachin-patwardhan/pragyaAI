using Microsoft.AspNetCore.Identity;

namespace PragyaAI.Persistence.Identity.Entities;

public sealed class PragyaRole : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;

    public bool IsSystemRole { get; set; }
}