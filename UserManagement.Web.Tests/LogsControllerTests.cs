using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Controllers;
using UserManagement.Web.Models.Logs;
using UserManagement.Web.Models.Users;
using UserManagement.WebMS.Controllers;
using Xunit.Abstractions;

namespace UserManagement.Web.Tests;

public class LogControllerTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    [Fact]
    public void Logs_WhenServiceReturnsLogs_ModelMustContainLogs()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var logs = SeedLogs().First();
        var testLog = new LogListItemViewModel
        {
            Id = logs.Id,
            Action = logs.Action,
            TimeStamp = logs.TimeStamp
        };

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.Logs();
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<LogListViewModel>();
        ((LogListViewModel)model).Items.Should() .BeEquivalentTo([testLog]);
    }

    [Fact]
    public void Logs_PaginationParametersSet_ReturnsViewResultWithPagination()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller =  CreateController();
        var logs = SeedLogs().ToList();
        for (var i = 1; i <= 10; i++) //Setup of multiple logs for pagination testing.
        {
            logs.Add(new Log
            {
                Id = i+1,
                UserId = i+1,
                Action = "testAction",
                EventInformation = "testEventInformation",
                TimeStamp = DateTime.UtcNow
            });
        }
        _logService
            .Setup(x => x.GetAll())
            .Returns(logs);

        // vars for pagination calculations
        var pageSize = 5;
        var page = 2;
        var totalPages = (int)Math.Ceiling(logs.Count / (float)pageSize);

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.Logs(pageSize, page);
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<LogListViewModel>();

        var pagination = ((LogListViewModel)model).Pagination; ;
        pagination.TotalPages.Should().Be(totalPages);
        pagination.PageSize.Should().Be(pageSize);
        pagination.CurrentPage.Should().Be(page);
    }

    [Fact]
    public void ViewLog_WhenLogExists_ModelMustContainLogById()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var logs =  new Log { Id = 1 };
        _logService
            .Setup(x => x.GetByLogId(It.IsAny<long>()))
            .Returns(logs);

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ViewLog(1);
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<ViewLogViewModel>();
        ((ViewLogViewModel)model).Log.Should().BeEquivalentTo(logs);
    }

    [Fact]
    public void ViewLog_WhenLogDoesNotExist_ModelMustContainLogById()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var logs =  new Log { Id = 1 };
        _logService
            .Setup(x => x.GetByLogId(2))
            .Returns(logs);

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ViewLog(99);
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<ViewLogViewModel>();
        ((ViewLogViewModel)model).Error.Should().Be("Invalid log id");
    }

    private IQueryable<Log> SeedLogs(long id = 1, long userId = 1, string action = "testAction", string eventInformation = "testEventInformation", DateTime timeStamp = default)
    {
        var logs = new[]
        {
            new Log
            {
                Id = id,
                UserId = userId,
                Action = action,
                EventInformation = eventInformation,
                TimeStamp = timeStamp
            }
        }.AsQueryable();

        _logService
            .Setup(s => s.GetAll())
            .Returns(logs);

        return logs;
    }

    private readonly Mock<ILogService> _logService = new();
    private readonly Mock<IUserService> _userService = new();

    public LogControllerTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    private LogsController CreateController() => new(_logService.Object, _userService.Object);
}
