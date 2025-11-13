using System;
using UserManagement.Models;
using UserManagement.Web.Models.Logs;

namespace UserManagement.Web.Models.Users;

public class UserListViewModel
{
    public List<UserListItemViewModel> Items { get; set; } = new();
    public UserListItemViewModel User { get; set; } = new()
    {
        Forename = "",
        Surname = "",
        Email = ""
    };
    public List<ViewLogItemViewModel> Logs { get; set; } = new();
    public string? Error { get; set; } = default!;
    public PaginationModel Pagination { get; set; } = new();
}

public class UserListItemViewModel
{
    public long Id { get; set; }
    public required string Forename { get; set; }
    public required string Surname { get; set; }
    public required string Email { get; set; }
    public bool IsActive { get; set; }
    public DateOnly DateOfBirth { get; set; }
}
