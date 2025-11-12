using System;
using UserManagement.Models;

namespace UserManagement.Web.Models.Users;

public class ViewUserViewModel
{
    public ViewUserItemViewModel User { get; set; } = new();
}

public class ViewUserItemViewModel : UserListItemViewModel
{

}
