using MediatR;

namespace PragyaAI.Application.Common.Pagination;

public abstract record PagedQuery<TResult> : IRequest<PagedResult<TResult>>
{


    private int _pageSize = PaginationDefaults.DefaultPageSize;

    public int PageNumber { get; init; } = PaginationDefaults.DefaultPageNumber;

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value <= 0
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(value, PaginationDefaults.MaxPageSize);
    }

    public string? SearchTerm { get; init; }

    public string? SortColumn { get; init; }

    public bool Descending { get; init; }
}