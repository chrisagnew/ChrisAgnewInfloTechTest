using System;
using System.Linq;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Implementations;

namespace UserManagement.Services.Tests;

public class LogServiceTests
{
    [Fact]
    public void GetAll_WhenContextReturnsEntities_MustReturnSameEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var logs = SeedLogs();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAll();

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeSameAs(logs);
    }

    [Fact]
    public void GetAllLogsForUser_WhenUserIdIsValid_MustReturnlogs()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var userId = 1;
        var logs = SeedLogs().Where(x => x.UserId == userId);

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAllLogsByUserId(userId);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEquivalentTo(logs);
    }

    [Fact]
    public void GetAllLogForUser_WhenUserIdIsNotValid_MustReturnEmpty()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var userId = 99;
        var logs = SeedLogs();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAllLogsByUserId(userId);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetByLogID_WhenValidLogId_MustReturnSameEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var log = SeedLogs();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetByLogId(log.First().Id);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeSameAs(log.First());
    }

    [Fact]
    public void GetByLogID_WhenInvalidLogId_MustReturnNull()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var log = SeedLogs().First();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetByLogId(log.Id+1);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeNull();
    }

    [Fact]
    public void LogEvent_WhenContextCalls_LogEventMustBeCalled()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();

        // Act: Invokes the method under test with the arranged parameters.
        service.LogEvent(2,"newEvent", "newEventAdded");

        // Assert: Verifies that the action of the method under test behaves as expected.
        _dataContext.Verify(x => x.Create(It.IsAny<Log>()), Times.Once());
    }

    private IQueryable<Log> SeedLogs(long id = 1, long userId = 1, string action = "", string eventInformation = "", DateTime timeStamp = default)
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

        _dataContext
            .Setup(s => s.GetAll<Log>())
            .Returns(logs);

        return logs;
    }

    private readonly Mock<IDataContext> _dataContext = new();
    private LogService CreateService() => new(_dataContext.Object);
}
