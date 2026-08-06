using MediatR;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.DeactivateTenant;

/// <summary>
/// Deactivates an existing tenant.
/// </summary>
public sealed record DeactivateTenantCommand(Guid Id)
    : IRequest<Result>;