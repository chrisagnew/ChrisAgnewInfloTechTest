using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagement.Models;
using UserManagement.Services.Domain.Implementations;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;

namespace UserManagement.WebMS.Controllers;

[Route("logs")]
public class LogsController(ILogService logService, IUserService userService) : Controller
{
    private readonly ILogService _logservice = logService;
    private readonly IUserService _userService = userService;

    private static LogListItemViewModel LogListItemViewModel(Log log)
    {
        return new LogListItemViewModel
        {
            Id = log.Id,
            Action = log.Action,
            TimeStamp = log.TimeStamp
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

    public IActionResult Logs(int pageSize = 10, int page = 1)
    {
        var items = _logservice.GetAll()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(LogListItemViewModel)
            .ToList();

        var totalPages = (int)Math.Ceiling(_logservice.GetAll().Count() / (float)pageSize);
        var endPage = (totalPages - 1);

        var model = new LogListViewModel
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
        return View(model);
    }

    [HttpGet("id")]
    public IActionResult ViewLog(long logId)
    {
        var log = _logservice.GetByLogId(logId);

        if (log is null)
        {
            return View(new ViewLogViewModel
            {
                Error = "Invalid log id"
            });
        }

        return View(new ViewLogViewModel
        {
            Log = ViewLogViewModel(log)
        });
    }
}
