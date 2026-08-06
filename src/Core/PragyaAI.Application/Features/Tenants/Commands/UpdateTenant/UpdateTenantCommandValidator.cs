using FluentValidation;

namespace PragyaAI.Application.Features.Tenants.Commands.UpdateTenant;

public sealed class UpdateTenantCommandValidator
    : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LicenseType)
            .IsInEnum();

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Phone)
            .MaximumLength(30);

        RuleFor(x => x.ContactPerson)
            .MaximumLength(200);

        RuleFor(x => x.LegalName)
            .MaximumLength(200);

    }
}