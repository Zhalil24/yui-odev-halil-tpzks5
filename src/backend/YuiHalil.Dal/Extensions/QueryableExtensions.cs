using Microsoft.EntityFrameworkCore;
using YuiHalil.Model.Paging;

namespace YuiHalil.Dal.Extensions;

public static class QueryableExtensions
{
    /// <summary>Counts and pages the query in the database (never in memory).</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PageQuery pageQuery,
        CancellationToken ct)
    {
        var totalCount = await query.LongCountAsync(ct);
        var items = await query
            .Skip((pageQuery.Page - 1) * pageQuery.PageSize)
            .Take(pageQuery.PageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, pageQuery.Page, pageQuery.PageSize, totalCount);
    }
}
