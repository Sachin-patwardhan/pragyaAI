using AutoMapper;
using MediatR;
using PragyaAI.Application.Common.Pagination;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Application.Features.Tenants.DTOs;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenants;

public sealed class GetTenantsQueryHandler
    : IRequestHandler<GetTenantsQuery, PagedResult<TenantListDto>>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IMapper _mapper;

    public GetTenantsQueryHandler(
        ITenantRepository tenantRepository,
        IMapper mapper)
    {
        _tenantRepository = tenantRepository
            ?? throw new ArgumentNullException(nameof(tenantRepository));

        _mapper = mapper
            ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PagedResult<TenantListDto>> Handle(
        GetTenantsQuery request,
        CancellationToken cancellationToken)
    {
        var pagedRequest = new PagedRequest
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            SortColumn = request.SortColumn,
            Descending = request.Descending
        };

        var result = await _tenantRepository.GetPagedAsync(
            pagedRequest,
            cancellationToken);

        return new PagedResult<TenantListDto>
        {
            Items = _mapper.Map<IReadOnlyList<TenantListDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }
}