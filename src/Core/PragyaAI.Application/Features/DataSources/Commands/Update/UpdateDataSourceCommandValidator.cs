using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.DataSources;
using System.Xml.Linq;

namespace PragyaAI.Application.Features.DataSources.Commands.Update;

public sealed class UpdateDataSourceCommandValidator
{
    private readonly IDataSourceRepository _dataSourceRepository;

    public UpdateDataSourceCommandValidator(
        IDataSourceRepository dataSourceRepository)
    {
        _dataSourceRepository = dataSourceRepository;
    }

    public async Task<IReadOnlyList<string>> ValidateAsync(
        UpdateDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new List<string>();

        if (command.Id == Guid.Empty)
        {
            errors.Add("Data Source Id is required.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            errors.Add("Data Source Name is required.");
        }

        if (command.AuthenticationType == AuthenticationType.Unknown)
        {
            errors.Add("Authentication Type is required.");
        }
        var existing = await _dataSourceRepository
    .GetByNameAsync(command.Name, cancellationToken)
    .ConfigureAwait(false);

        if (existing is not null && existing.Id != command.Id)
        {
            errors.Add("Data Source Name must be unique.");
        }

        return errors;
    }
}