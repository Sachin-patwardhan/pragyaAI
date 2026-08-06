using FluentValidation;

namespace PragyaAI.Application.Features.Tenants.Commands.ActivateTenant;

/// <summary>
/// Validates ActivateTenantCommand.
/// </summary>
public sealed class ActivateTenantCommandValidator
    : AbstractValidator<ActivateTenantCommand>
{
    public ActivateTenantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}