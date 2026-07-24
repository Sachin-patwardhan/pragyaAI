using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Register;

public sealed record RegisterDataSourceCommand(
    string Name,
    DataSourceType Type,
    AuthenticationType AuthenticationType,
    RegisterDataSourceConnectionSettings ConnectionSettings,
    string? Description = null);
