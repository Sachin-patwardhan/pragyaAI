using FluentValidation;
using PragyaAI.Application.Common.Pagination;

namespace PragyaAI.Application.Features.Tenants.Queries.GetTenants;

public sealed class GetTenantsQueryValidator
    : AbstractValidator<GetTenantsQuery>
{
    public GetTenantsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(
                PaginationDefaults.DefaultPageSize,
                PaginationDefaults.MaxPageSize);

        RuleFor(x => x.SortColumn)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.SortColumn));

        RuleFor(x => x.SearchTerm)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm));
    }
}