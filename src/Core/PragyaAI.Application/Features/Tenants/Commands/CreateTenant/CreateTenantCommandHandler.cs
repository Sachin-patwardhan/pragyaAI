using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.Tenants;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.CreateTenant;

public sealed class CreateTenantCommandHandler
    : IRequestHandler<CreateTenantCommand, Result<Guid>>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTenantCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
    }

    // Replace this Handle() method
    public async Task<Result<Guid>> Handle(
        CreateTenantCommand request,
        CancellationToken cancellationToken)
    {
        if (await _tenantRepository.ExistsByCodeAsync(
                request.Code,
                cancellationToken))
        {
            return Result<Guid>.Failure(
                TenantErrors.CodeAlreadyExists(request.Code));
        }

        var tenant = new Tenant(
            Guid.NewGuid(),
            request.Code,
            request.Name,
            request.LicenseType,
            request.LegalName,
            request.ContactPerson,
            request.Email,
            request.Phone);

        await _tenantRepository.AddAsync(
            tenant,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result<Guid>.Success(tenant.Id);
    }
}