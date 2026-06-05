using System.Runtime.CompilerServices;

namespace Infrastructure.Results;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    private int TotalPage =>
    (int)Math.Ceiling(TotalCount / (double)PageSize); 
    private bool HasNextPage => Page < TotalPage;
    private bool HasPreviousPage => Page > 1;

    private PagedResult(IReadOnlyList<T> item, int totalcount, int page, int pageSize)
    {
        Items = item;
        TotalCount = totalcount;
        Page = page;
        PageSize = pageSize;
    }

    public static PagedResult<T> Ok(IReadOnlyList<T> items, int totalcount, int page, int pageSize)
            => new(items, totalcount, page, pageSize);
}
