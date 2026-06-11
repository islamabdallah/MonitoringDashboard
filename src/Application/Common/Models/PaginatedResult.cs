namespace Application.Common.Models;

public class PaginatedResult<T>
{
    public PaginatedResult() { }

    public PaginatedResult(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items       = items;
        TotalCount  = totalCount;
        PageNumber  = pageNumber;
        PageSize    = pageSize;
    }

    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
