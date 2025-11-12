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
        var logs = SetupLogs();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAll();

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeSameAs(logs);
    }

    [Fact]
    public void GetAllLogsForUser_WhenContextReturnsEntities_MustReturnSameEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var userId = 1;
        var logs = SetupLogs().Where(x => x.UserId == userId);

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAllLogsForUser(userId);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEquivalentTo(logs);
    }

    private IQueryable<Log> SetupLogs(long id = 1, long userId = 1, string action = "", string eventInformation = "", DateTime timeStamp = default)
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
