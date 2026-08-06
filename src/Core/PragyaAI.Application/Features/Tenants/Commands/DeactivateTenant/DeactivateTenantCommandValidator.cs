using FluentValidation;

namespace PragyaAI.Application.Features.Tenants.Commands.DeactivateTenant;

/// <summary>
/// Validates DeactivateTenantCommand.
/// </summary>
public sealed class DeactivateTenantCommandValidator
    : AbstractValidator<DeactivateTenantCommand>
{
    public DeactivateTenantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}