using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Features.DataSources.Commands.Update;

public sealed record UpdateDataSourceCommand(
    Guid Id,
    string Name,
    AuthenticationType AuthenticationType,
    string? ConnectionString,
    string? Description);