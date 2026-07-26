using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Commands.Update;

public sealed class UpdateDataSourceCommandHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;
    private readonly UpdateDataSourceCommandValidator _validator;

    public UpdateDataSourceCommandHandler(
        IDataSourceRepository dataSourceRepository,
        UpdateDataSourceCommandValidator validator)
    {
        _dataSourceRepository = dataSourceRepository;
        _validator = validator;
    }

    public async Task HandleAsync(
        UpdateDataSourceCommand command,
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

        var dataSource = await _dataSourceRepository
            .GetByIdAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);

        if (dataSource is null)
        {
            throw new InvalidOperationException(
                $"Data source '{command.Id}' was not found.");
        }

        dataSource.Update(
            command.Name,
            command.AuthenticationType,
            command.ConnectionString,
            command.Description);

        await _dataSourceRepository
            .UpdateAsync(dataSource, cancellationToken)
            .ConfigureAwait(false);
    }
}