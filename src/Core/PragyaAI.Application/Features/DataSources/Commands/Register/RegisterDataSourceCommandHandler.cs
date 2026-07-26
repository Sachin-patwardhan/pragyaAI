using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Application.Contracts.Integration.Models;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Commands.Register;

public sealed class RegisterDataSourceCommandHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;
    private readonly IDataSourceConnectorFactory _connectorFactory;
    private readonly RegisterDataSourceCommandValidator _validator;

    public RegisterDataSourceCommandHandler(
        IDataSourceRepository dataSourceRepository,
        IDataSourceConnectorFactory connectorFactory,
        RegisterDataSourceCommandValidator validator)
    {
        _dataSourceRepository = dataSourceRepository;
        _connectorFactory = connectorFactory;
        _validator = validator;
    }

    public async Task<Guid> HandleAsync(
        RegisterDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = await _validator.ValidateAsync(command, cancellationToken).ConfigureAwait(false);
        if (validationErrors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", validationErrors), nameof(command));
        }
        var connectorSettings =
    new ConnectionSettings(
        command.ConnectionSettings.Server,
        command.ConnectionSettings.Database);

        var connector = _connectorFactory.Create(command.Type);

        await connector.ValidateConnectionSettingsAsync(
                connectorSettings,
                cancellationToken)
            .ConfigureAwait(false);
        var dataSource = new DataSource(
            Guid.NewGuid(),
            command.Name,
            command.Type,
            command.AuthenticationType,
            connectionString: null,
            description: command.Description);

        await _dataSourceRepository.AddAsync(dataSource, cancellationToken).ConfigureAwait(false);
        return dataSource.Id;
    }
}
