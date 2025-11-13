using System;
namespace UserManagement.Web.Models.Logs;

public class ViewLogViewModel
{
    public ViewLogItemViewModel Log { get; set; } = new();
    public List<ViewLogItemViewModel> LogList { get; set; } = new();
    public string? Error { get; set; } = default!;
}

public class ViewLogItemViewModel : LogListViewModel
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Action { get; set; }
    public string EventInformation { get; set; } = default!;
    public DateTime TimeStamp { get; set; }
}
