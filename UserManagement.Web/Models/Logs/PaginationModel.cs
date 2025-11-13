namespace UserManagement.Web.Models.Logs;

public class PaginationModel
{
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public long CurrentPage { get; set; }
    public long PageSize { get; set; }
    public long EndPage { get; set; }
}
