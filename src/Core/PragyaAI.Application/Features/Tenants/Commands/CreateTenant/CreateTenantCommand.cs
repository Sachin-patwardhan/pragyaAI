using MediatR;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.CreateTenant;

public sealed record CreateTenantCommand(
    string Code,
    string Name,
    LicenseType LicenseType,
    string? LegalName,
    string? ContactPerson,
    string? Email,
    string? Phone)
    : IRequest<Result<Guid>>;