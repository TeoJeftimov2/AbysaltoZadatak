namespace AbySalto.Mid.Application.Common;

/// <summary>One page of results plus the paging metadata a client needs to render page controls.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
