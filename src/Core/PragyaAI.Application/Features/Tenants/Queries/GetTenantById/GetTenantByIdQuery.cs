using MediatR;
using PragyaAI.Application.Features.Tenants.DTOs;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenantById;

public sealed record GetTenantByIdQuery(Guid Id)
    : IRequest<TenantDto?>;