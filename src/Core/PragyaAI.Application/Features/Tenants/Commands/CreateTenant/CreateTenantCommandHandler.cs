using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.SharedKernel.Common;

namespace PragyaAI.Application.Features.Tenants.Commands.CreateTenant;

public sealed class CreateTenantCommandHandler
    : IRequestHandler<CreateTenantCommand, Result<Guid>>
{
    private readonly ITenantRepository _tenantRepository;

    public CreateTenantCommandHandler(
        ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<Result<Guid>> Handle(
        CreateTenantCommand request,
        CancellationToken cancellationToken)
    {
        // Business logic will be implemented after
        // the repository implementation and Tenant
        // aggregate factory are ready.

        throw new NotImplementedException();
    }
}