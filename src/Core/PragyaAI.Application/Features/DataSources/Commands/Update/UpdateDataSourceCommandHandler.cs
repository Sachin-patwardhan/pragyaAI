using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Commands.Update;

public sealed class UpdateDataSourceCommandHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;
    private readonly IDataSourceConnectorFactory _connectorFactory;
    private readonly UpdateDataSourceCommandValidator _validator;

    public UpdateDataSourceCommandHandler(
        IDataSourceRepository dataSourceRepository,
        IDataSourceConnectorFactory connectorFactory,
        UpdateDataSourceCommandValidator validator)
    {
        _dataSourceRepository = dataSourceRepository;
        _connectorFactory = connectorFactory;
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

        // Keeps the handler aligned with the Register workflow.
        // The current connector contract has no input parameters for
        // connection settings, so this validates using the existing API.
        var connector = _connectorFactory.Create(dataSource.Type);

        await connector
            .ValidateConnectionSettingsAsync(cancellationToken)
            .ConfigureAwait(false);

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