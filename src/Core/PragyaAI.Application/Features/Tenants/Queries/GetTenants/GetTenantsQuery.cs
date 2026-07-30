using PragyaAI.Application.Common.Pagination;
using PragyaAI.Application.Features.Tenants.DTOs;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenants;

public sealed record GetTenantsQuery
    : PagedQuery<TenantListDto>;