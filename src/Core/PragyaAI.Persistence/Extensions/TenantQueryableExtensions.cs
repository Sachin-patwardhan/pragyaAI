using Microsoft.EntityFrameworkCore;
using PragyaAI.Domain.Tenants;

namespace PragyaAI.Persistence.Extensions;

/// <summary>
/// Provides reusable query extensions for <see cref="Tenant"/>.
/// </summary>
internal static class TenantQueryableExtensions
{
    /// <summary>
    /// Applies a search filter to the tenant query.
    /// </summary>
    public static IQueryable<Tenant> ApplySearch(
        this IQueryable<Tenant> query,
        string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return query;
        }

        searchTerm = searchTerm.Trim();

        return query.Where(t =>
            EF.Functions.Like(t.Code, $"%{searchTerm}%") ||
            EF.Functions.Like(t.Name, $"%{searchTerm}%"));
    }

    /// <summary>
    /// Applies sorting to the tenant query.
    /// </summary>
    public static IQueryable<Tenant> ApplySorting(
        this IQueryable<Tenant> query,
        string? sortColumn,
        bool descending)
    {
        return (sortColumn?.Trim().ToLowerInvariant()) switch
        {
            "code" => descending
                ? query.OrderByDescending(t => t.Code)
                : query.OrderBy(t => t.Code),

            "name" => descending
                ? query.OrderByDescending(t => t.Name)
                : query.OrderBy(t => t.Name),

            "status" => descending
                ? query.OrderByDescending(t => t.Status)
                : query.OrderBy(t => t.Status),

            "licensetype" => descending
                ? query.OrderByDescending(t => t.LicenseType)
                : query.OrderBy(t => t.LicenseType),

            "createdonutc" => descending
                ? query.OrderByDescending(t => t.CreatedOnUtc)
                : query.OrderBy(t => t.CreatedOnUtc),

            "modifiedonutc" => descending
                ? query.OrderByDescending(t => t.ModifiedOnUtc)
                : query.OrderBy(t => t.ModifiedOnUtc),

            _ => query.OrderBy(t => t.Name)
        };
    }
}