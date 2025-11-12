using System;

namespace UserManagement.Web.Models.Logs;

public class LogListViewModel
{
    public List<LogListItemViewModel> Items { get; set; } = new();
    public PaginationModel Pagination { get; set; } = new();

}


public class LogListItemViewModel
{
    public long Id { get; set; }
    public string? Action { get; set; }
    public DateTime TimeStamp { get; set; }

}
