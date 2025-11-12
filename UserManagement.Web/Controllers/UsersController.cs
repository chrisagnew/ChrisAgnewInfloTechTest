using System;
using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Implementations;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;

namespace UserManagement.WebMS.Controllers;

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
    public ViewResult List()
    {
        var items = _userService.GetAll().Select(CreateUserListItemViewModel);

        var model = new UserListViewModel
        {
            Items = items.ToList()
        };

        return View("List",model);
    }

    [HttpGet("userActivity")]
    public IActionResult ListByActive(bool activeStatus)
    {
        var items = _userService.FilterByActive(activeStatus).Select(CreateUserListItemViewModel);

        var model = new UserListViewModel
        {
            Items = items.ToList()
        };

        return View("List",model);
    }

    [HttpGet("AddUser")]
    public ViewResult AddUser()
    {
        return View();
    }

    [HttpGet("id")]
    public IActionResult ViewUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View(List());
        }

        var logs = _logService.GetAllLogsForUser(userId);

        return View(new UserListViewModel
        {
            User = CreateUserListItemViewModel(user),
            Logs = logs.Select(ViewLogViewModel).ToList()
        });

    }

    [HttpGet("EditUser")]
    public ViewResult EditUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View(List());
        }


        return View(new UserListViewModel
        {
            User = CreateUserListItemViewModel(user)
        });
    }

    [HttpGet("DeleteUser")]
    public ViewResult DeleteUser(long userId)
    {
        var user = _userService.GetByUserId(userId);

        if (user is null)
        {
            return View();
        }

        return View(new UserListViewModel
        {
            User = CreateUserListItemViewModel(user)
        });
    }

    [HttpPost]
    public IActionResult CreateUser(User newUser)
    {
        _userService.CreateUser(newUser);

        return RedirectToAction(nameof(List));
    }

    [HttpPost("UpdateUser")]
    public IActionResult UpdateUser(User user)
    {
        _userService.UpdateUser(user);

        return RedirectToAction(nameof(List));
    }

    [HttpPost("DeleteUser")]
    public IActionResult DeleteUser(User deleteUser)
    {
        _userService.DeleteUser(deleteUser);

        return RedirectToAction(nameof(List));
    }
}
