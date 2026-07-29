using FluentValidation;

namespace PragyaAI.Application.Features.Tenants.Commands.CreateTenant;

/// <summary>
/// Validates the CreateTenant command.
/// </summary>
public sealed class CreateTenantCommandValidator
    : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LicenseType)
            .IsInEnum();

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Phone)
            .MaximumLength(25)
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}