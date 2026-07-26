using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Commands.Delete;

public sealed class DeleteDataSourceCommandHandler
{
    private readonly IDataSourceRepository _repository;
    private readonly DeleteDataSourceCommandValidator _validator;

    public DeleteDataSourceCommandHandler(
        IDataSourceRepository repository,
        DeleteDataSourceCommandValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task HandleAsync(
        DeleteDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = await _validator
            .ValidateAsync(command, cancellationToken)
            .ConfigureAwait(false);

        if (validationErrors.Count > 0)
        {
            throw new ArgumentException(
                string.Join(" ", validationErrors),
                nameof(command));
        }

        await _repository
            .DeleteAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
    }
}