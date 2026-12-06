using YuiHalil.Model.Paging;

namespace YuiHalil.Model.Queries;

public sealed record CustomerListQuery : PageQuery
{
    /// <summary>Matches first name, last name or email (case-insensitive, contains).</summary>
    public string? Search { get; init; }
}
