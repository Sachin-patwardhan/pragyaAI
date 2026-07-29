namespace PragyaAI.Application.Features.Tenants.DTOs;

/// <summary>
/// Represents tenant data transferred between layers.
/// </summary>
public sealed class TenantDto
{
    public Guid Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? LegalName { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public string LicenseType { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;
}