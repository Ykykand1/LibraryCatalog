namespace LibraryCatalog.Models;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages =>
        //perdorim Ceiling per te rrumbullakosur numri total te faqeve ne numr me te afert
        //
      (int) Math.Ceiling(TotalCount / (double)PageSize);
}