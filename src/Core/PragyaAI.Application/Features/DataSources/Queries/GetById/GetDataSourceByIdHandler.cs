using PragyaAI.Application.Contracts.Persistence;

namespace PragyaAI.Application.Features.DataSources.Queries.GetById;

public sealed class GetDataSourceByIdHandler
{
    private readonly IDataSourceRepository _dataSourceRepository;

    public GetDataSourceByIdHandler(IDataSourceRepository dataSourceRepository)
    {
        _dataSourceRepository = dataSourceRepository;
    }

    public async Task<DataSourceDto?> HandleAsync(
        GetDataSourceByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var dataSource = await _dataSourceRepository
            .GetByIdAsync(query.Id, cancellationToken)
            .ConfigureAwait(false);

        if (dataSource is null)
        {
            return null;
        }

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
}
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace PragyaAI.Application.Features.DataSources.Queries.GetById
//{
//    internal class GetDataSourceByIdHandler
//    {
//    }
//}
