using FluentValidation;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenants;

public sealed class GetTenantsQueryValidator
    : AbstractValidator<GetTenantsQuery>
{
    public GetTenantsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }
}