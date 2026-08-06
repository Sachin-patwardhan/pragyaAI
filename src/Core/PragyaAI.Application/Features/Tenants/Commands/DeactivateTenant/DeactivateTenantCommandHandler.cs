using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.DeactivateTenant;

/// <summary>
/// Handles tenant deactivation.
/// </summary>
public sealed class DeactivateTenantCommandHandler
    : IRequestHandler<DeactivateTenantCommand, Result>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateTenantCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeactivateTenantCommand request,
        CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (tenant is null)
        {
            return Result.Failure(
                TenantErrors.NotFound(request.Id));
        }

        if (tenant.Status == TenantStatus.Inactive)
        {
            return Result.Failure(
                TenantErrors.AlreadyInactive());
        }

        tenant.Deactivate();

        await _tenantRepository.UpdateAsync(
            tenant,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}