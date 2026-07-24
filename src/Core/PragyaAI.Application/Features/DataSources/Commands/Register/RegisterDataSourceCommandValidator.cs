using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Commands.Register;

public sealed class RegisterDataSourceCommandValidator
{
    private readonly IDataSourceRepository _dataSourceRepository;

    public RegisterDataSourceCommandValidator(IDataSourceRepository dataSourceRepository)
    {
        _dataSourceRepository = dataSourceRepository;
    }

    public async Task<IReadOnlyList<string>> ValidateAsync(
        RegisterDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            errors.Add("Data Source Name is required.");
        }

        if (command.Type == DataSourceType.Unknown)
        {
            errors.Add("Data Source Type is required.");
        }

        if (command.AuthenticationType == AuthenticationType.Unknown)
        {
            errors.Add("Authentication Type is required.");
        }

        if (command.ConnectionSettings is null)
        {
            errors.Add("Connection settings are required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(command.ConnectionSettings.Server))
        {
            errors.Add("Server is required.");
        }

        if (string.IsNullOrWhiteSpace(command.ConnectionSettings.Database))
        {
            errors.Add("Database is required.");
        }

        var name = command.Name.Trim();

        if (errors.Count == 0)
        {
            var existing = await _dataSourceRepository
                .GetByNameAsync(name, cancellationToken)
                .ConfigureAwait(false);

            if (existing is not null)
            {
                errors.Add("Data Source Name must be unique.");
            }
        }

        return errors;
    }
}
