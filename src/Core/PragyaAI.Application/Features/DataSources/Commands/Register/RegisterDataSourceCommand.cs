using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Commands.Register;

public sealed record RegisterDataSourceCommand(
    string Name,
    DataSourceType Type,
    AuthenticationType AuthenticationType,
    RegisterDataSourceConnectionSettings ConnectionSettings,
    string? Description = null);
