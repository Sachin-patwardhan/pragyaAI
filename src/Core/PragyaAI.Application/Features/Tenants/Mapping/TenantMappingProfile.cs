using AutoMapper;
using PragyaAI.Application.Features.Tenants.DTOs;
using PragyaAI.Domain.Tenants;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PragyaAI.Application.Features.Tenants.Mappings;

public sealed class TenantMappingProfile : Profile
{
    public TenantMappingProfile()
    {
        CreateMap<Tenant, TenantListDto>();

        CreateMap<Tenant, TenantDetailsDto>();

        CreateMap<Tenant, TenantDto>();
    }
}