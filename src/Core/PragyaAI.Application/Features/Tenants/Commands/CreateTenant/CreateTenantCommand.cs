using MediatR;
using PragyaAI.Domain.Tenants;

namespace PragyaAI.Application.Features.Tenants.Commands.CreateTenant;

/// <summary>
/// Command to create a new tenant.
/// </summary>
public sealed record CreateTenantCommand(
    string Code,
    string Name,
    LicenseType LicenseType,
    string? LegalName,
    string? ContactPerson,
    string? Email,
    string? Phone)
    : IRequest<Guid>;