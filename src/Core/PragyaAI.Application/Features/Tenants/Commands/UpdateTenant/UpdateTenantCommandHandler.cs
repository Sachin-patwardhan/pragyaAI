using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.UpdateTenant;

public sealed class UpdateTenantCommandHandler
    : IRequestHandler<UpdateTenantCommand, Result>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTenantCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateTenantCommand request,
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

        tenant.Rename(request.Name);

        tenant.UpdateContact(
            request.LegalName,
            request.ContactPerson,
            request.Email,
            request.Phone);

        tenant.ChangeLicense(request.LicenseType);

        await _tenantRepository.UpdateAsync(
            tenant,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}