namespace Task_Sortech.Helper;

public class PaginatedList<T>:List<T>
{
    public PaginatedList(IEnumerable<T> items, int currantPage,int pageSize, int totalCount)
    {
        CurrantPage = currantPage;
        TotalPages = (int)Math.Ceiling(totalCount/(double)pageSize);
        PageSize = pageSize;
        TotalCount = totalCount;
        AddRange(items);
    }

    public int CurrantPage { get; set; }

    public int TotalPages { get; set; }
    
    public int PageSize { get; set; }

    public int TotalCount { get; set; }


    public static PaginatedList<T> Create(IQueryable<T> source, int PageNumber,  int pageSize)
    {
        var count = source.Count();
        var items = source.Skip((PageNumber - 1) * pageSize).Take(pageSize).ToList();
        
        return new PaginatedList<T>(items, PageNumber, pageSize, count);
    }
}