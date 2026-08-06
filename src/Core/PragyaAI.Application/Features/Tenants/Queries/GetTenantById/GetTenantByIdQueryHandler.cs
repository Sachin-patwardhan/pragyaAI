using AutoMapper;
using MediatR;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Application.Features.Tenants.DTOs;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenantById;

internal sealed class GetTenantByIdQueryHandler
    : IRequestHandler<GetTenantByIdQuery, TenantDto?>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IMapper _mapper;

    public GetTenantByIdQueryHandler(
        ITenantRepository tenantRepository,
        IMapper mapper)
    {
        _tenantRepository = tenantRepository;
        _mapper = mapper;
    }

    public async Task<TenantDto?> Handle(
        GetTenantByIdQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (tenant is null)
        {
            return null;
        }

        return _mapper.Map<TenantDto>(tenant);
    }
}