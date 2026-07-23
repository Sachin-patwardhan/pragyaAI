using PragyaAI.Application.Contracts.Integration;
using PragyaAI.Application.Contracts.Persistence;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Register;

public sealed class RegisterDataSourceHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;
    private readonly IDataSourceConnectorFactory _connectorFactory;

    public RegisterDataSourceHandler(
        IDataSourceRepository dataSourceRepository,
        IDataSourceConnectorFactory connectorFactory)
    {
        _dataSourceRepository = dataSourceRepository;
        _connectorFactory = connectorFactory;
    }

    public async Task<Guid> HandleAsync(
        RegisterDataSourceCommand command,
        CancellationToken cancellationToken = default)
    {
        var connector = _connectorFactory.Create(command.Type);
        if (!await connector.CanConnectAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new InvalidOperationException($"Unable to connect to {command.Type}.");
        }

        var dataSource = new DataSource(
            Guid.NewGuid(),
            command.Name,
            command.Type,
            command.AuthenticationType,
            connectionString: command.ConnectionString,
            description: command.Description);

        await _dataSourceRepository.AddAsync(dataSource, cancellationToken).ConfigureAwait(false);
        return dataSource.Id;
    }
}
