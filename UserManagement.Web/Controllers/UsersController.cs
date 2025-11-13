using System;
using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;

namespace UserManagement.Web.Controllers;

[Route("users")]
public class UsersController(IUserService userService, ILogService logService) : Controller
{
    private readonly IUserService _userService = userService;
    private readonly ILogService _logService = logService;

    private static UserListItemViewModel CreateUserListItemViewModel(User user)
    {
        return new UserListItemViewModel
        {
            Id = user.Id,
            Forename = user.Forename,
            Surname = user.Surname,
            Email = user.Email,
            IsActive = user.IsActive,
            DateOfBirth = user.DateOfBirth
        };
    }

    private static User ViewModelToUser(UserListItemViewModel view) =>
        new()
        {
            Id = view.Id,
            Forename = view.Forename,
            Surname = view.Surname,
            Email = view.Email,
            IsActive = view.IsActive,
            DateOfBirth = view.DateOfBirth
        };

    private static ViewLogItemViewModel ViewLogViewModel(Log log)
    {
        return new ViewLogItemViewModel
        {
            Id = log.Id,
            UserId = log.UserId,
            Action = log.Action,
            EventInformation = log.EventInformation,
            TimeStamp = log.TimeStamp
        };
    }

    [HttpGet]
    public IActionResult Users(int pageSize = 10, int page = 1)
    {
        var items = _userService.GetAll()
            .OrderBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(CreateUserListItemViewModel)
            .ToList();

        var totalPages = (int)Math.Ceiling(_userService.GetAll().Count() / (float)pageSize);
        var endPage = (totalPages - 1);

        var model = new UserListViewModel
        {
            Items = items,
            Pagination = new PaginationModel
            {
                TotalItems = items.Count,
                TotalPages = totalPages,
                CurrentPage = page,
                EndPage = endPage,
                PageSize = pageSize
            }
        };

        return View("Users", model);
    }

    [HttpGet("userActivity")]
    public IActionResult ListByActive(bool activeStatus, int pageSize = 10, int page = 1)
    {
        var items = _userService.FilterByActive(activeStatus)
            .OrderBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(CreateUserListItemViewModel)
            .ToList();

        var totalPages = (int)Math.Ceiling(_userService.FilterByActive(activeStatus).Count() / (float)pageSize);
        var endPage = (totalPages - 1);

        var model = new UserListViewModel
        {
            Items = items,
            Pagination = new PaginationModel
            {
                TotalItems = items.Count,
                TotalPages = totalPages,
                CurrentPage = page,
                EndPage = endPage,
                PageSize = pageSize
            }
        };

        return View(activeStatus ? "ListActive" : "ListInactive", model);
    }

    [HttpGet("id")]
    public IActionResult ViewUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View(new UserListViewModel
            {
                Error = "Invalid User."
            });
        }

        var logs = _logService.GetAllLogsByUserId(userId);

        return View(new UserListViewModel
        {
            User = CreateUserListItemViewModel(user),
            Logs = logs.Select(ViewLogViewModel).ToList()
        });
    }

    [HttpGet("AddUser")]
    public ViewResult AddUser()
    {
        return View();
    }

    [HttpGet("EditUser")]
    public ViewResult EditUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View(new UserListViewModel
            {
                Error = "Invalid User."
            });
        }

        return View(CreateUserListItemViewModel(user));
    }

    [HttpGet("DeleteUser")]
    public ViewResult DeleteUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View(new UserListViewModel
                {
                    Error = "Invalid User."
                });
        }

        return View(CreateUserListItemViewModel(user));
    }

    [HttpPost("AddUser")]
    public IActionResult CreateUser(UserListItemViewModel user)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(AddUser));
        }
        _userService.CreateUser(ViewModelToUser(user));

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("UpdateUser")]
    public IActionResult UpdateUser(UserListItemViewModel user)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(EditUser));
        }
        _userService.UpdateUser(ViewModelToUser(user));

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("DeleteUser")]
    public IActionResult DeleteUser(UserListItemViewModel deleteUser)
    {
        if (!ModelState.IsValid)
        {
            return View(deleteUser);
        }
        _userService.DeleteUser(ViewModelToUser(deleteUser));

        return RedirectToAction(nameof(Users));
    }
}
