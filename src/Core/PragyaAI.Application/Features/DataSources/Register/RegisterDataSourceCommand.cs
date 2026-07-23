using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Register;

public sealed record RegisterDataSourceCommand(
    string Name,
    DataSourceProvider Provider,
    AuthenticationType AuthenticationType,
    string? ConnectionString = null,
    string? Description = null);
