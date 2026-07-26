using PragyaAI.Application.Features.DataSources;
using PragyaAI.Domain.DataSources;

namespace PragyaAI.Application.Common.Mapping;

public static class DataSourceMapper
{
    public static DataSourceDto ToDto(this DataSource dataSource)
    {
        ArgumentNullException.ThrowIfNull(dataSource);

        return new DataSourceDto
        {
            Id = dataSource.Id,
            Name = dataSource.Name,
            Type = dataSource.Type,
            AuthenticationType = dataSource.AuthenticationType,
            IsEnabled = dataSource.IsEnabled,
            CreatedOnUtc = dataSource.CreatedOnUtc,
            ModifiedOnUtc = dataSource.ModifiedOnUtc
        };
    }

    public static IReadOnlyList<DataSourceDto> ToDtoList(
        this IEnumerable<DataSource> dataSources)
    {
        ArgumentNullException.ThrowIfNull(dataSources);

        return dataSources
            .Select(x => x.ToDto())
            .ToList();
    }
}