using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.ActivateTenant;

/// <summary>
/// Handles tenant activation.
/// </summary>
public sealed class ActivateTenantCommandHandler
    : IRequestHandler<ActivateTenantCommand, Result>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateTenantCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ActivateTenantCommand request,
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

        if (tenant.Status == TenantStatus.Active)
        {
            return Result.Failure(
                TenantErrors.AlreadyActive());
        }

        tenant.Activate();

        await _tenantRepository.UpdateAsync(
            tenant,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}