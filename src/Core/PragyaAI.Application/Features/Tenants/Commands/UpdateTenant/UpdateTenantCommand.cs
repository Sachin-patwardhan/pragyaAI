using MediatR;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.UpdateTenant;

public sealed record UpdateTenantCommand(
    Guid Id,
    string Name,
    LicenseType LicenseType,
    string? LegalName,
    string? ContactPerson,
    string? Email,
    string? Phone)
    : IRequest<Result>;