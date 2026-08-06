using FluentValidation;
using PragyaAI.Application.Common.Pagination;
namespace PragyaAI.Application.Features.Tenants.Queries.GetTenants;

public sealed class GetTenantQueryValidator
    : AbstractValidator<GetTenantsQuery>
{
    public GetTenantQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }
}