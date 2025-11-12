using System;
using UserManagement.Models;
using UserManagement.Web.Models.Logs;

namespace UserManagement.Web.Models.Users;

public class SingleUserViewModel
{
    public SingleUserItemViewModel User { get; set; } = new();

    public List<LogListViewModel> Logs { get; set; } = new();
}

public class SingleUserItemViewModel : UserListItemViewModel
{

}
