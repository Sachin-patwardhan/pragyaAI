using MediatR;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.ActivateTenant;

/// <summary>
/// Activates an existing tenant.
/// </summary>
public sealed record ActivateTenantCommand(Guid Id)
    : IRequest<Result>;