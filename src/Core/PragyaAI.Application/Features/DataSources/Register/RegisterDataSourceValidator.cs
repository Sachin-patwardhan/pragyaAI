using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Register;

public sealed class RegisterDataSourceValidator
{
    public IReadOnlyList<string> Validate(RegisterDataSourceCommand command)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            errors.Add("Name is required.");
        }

        if (command.Provider == DataSourceProvider.Unknown)
        {
            errors.Add("Provider is required.");
        }

        if (command.AuthenticationType == AuthenticationType.Unknown)
        {
            errors.Add("Authentication type is required.");
        }

        return errors;
    }
}
