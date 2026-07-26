using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Commands.Delete;

public sealed class DeleteDataSourceCommandValidator
{
    private readonly IDataSourceRepository _repository;

    public DeleteDataSourceCommandValidator(
        IDataSourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<string>> ValidateAsync(
        DeleteDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new List<string>();

        if (command.Id == Guid.Empty)
        {
            errors.Add("Data Source Id is required.");
            return errors;
        }

        var existing = await _repository
            .GetByIdAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);

        if (existing is null)
        {
            errors.Add("Data Source not found.");
        }

        return errors;
    }
}