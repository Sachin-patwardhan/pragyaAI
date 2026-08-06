namespace PragyaAI.Application.Common.Pagination;

public sealed record PagedRequest
{
    public int PageNumber { get; init; } = PaginationDefaults.DefaultPageNumber;

    public int PageSize { get; init; } = PaginationDefaults.DefaultPageSize;

    public string? SearchTerm { get; init; }

    public string? SortColumn { get; init; }

    public bool Descending { get; init; }
}