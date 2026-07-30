using PragyaAI.Domain.Tenants;

namespace PragyaAI.Application.Features.Tenants.DTOs;

public sealed record TenantListDto
{
    public Guid Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public LicenseType LicenseType { get; init; }

    public TenantStatus Status { get; init; }

    public DateTime CreatedOnUtc { get; init; }

    public DateTime? ModifiedOnUtc { get; init; }
}
