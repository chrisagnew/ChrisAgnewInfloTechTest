using System;
using System.Linq;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Implementations;
using UserManagement.Services.Domain.Interfaces;

namespace UserManagement.Services.Tests;

public class UserServiceTests
{
    [Fact]
    public void GetAll_WhenContextReturnsEntities_MustReturnSameEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var users = SetupUsers();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetAll();

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeSameAs(users);
    }

    [Fact]
    public void FilterByActive_WhenContextReturnsEntities_MustReturnActiveEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var users = SetupUsers(isActive: true);
        var activeUsers = users.Where(x => x.IsActive);

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.FilterByActive(true);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEquivalentTo(activeUsers);
    }

    [Fact]
    public void FilterByInactive_WhenContextReturnsEntities_MustReturnInactiveEntities()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var users = SetupUsers(isActive: false);
        var inactiveUsers = users.Where(x => !x.IsActive);

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.FilterByActive(false);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEquivalentTo(inactiveUsers);
    }

    [Fact]
    public void GetByUserId_WhenContextReturnsEntity_MustReturnCorrectEntity()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var users = SetupUsers();
        var user = users.First();

        // Act: Invokes the method under test with the arranged parameters.
        var result = service.GetByUserId(user.Id);


        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeEquivalentTo(user);

    }

    [Fact]
    public void CreateUser_WhenContextReturnsEntity_CreateCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = SetupUsers().First();
        // var user = new User
        // {
        //     Forename = "Created",
        //     Surname = "User",
        //     Email = "created@user.com",
        //     IsActive = true,
        //     DateOfBirth = new DateOnly(1999, 05, 11)
        // };

        // Act: Invokes the method under test with the arranged parameters.
        service.CreateUser(user);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _dataContext.Verify(x => x.Create(It.Is<User>(u => u.Id == user.Id)), Times.Once);
    }

    [Fact]
    public void CreateUser_WhenContextReturnsEntity_CreateLogEventCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = new User
        {
            Forename = "Created",
            Surname = "User",
            Email = "created@user.com",
            IsActive = true,
            DateOfBirth = new DateOnly(1999, 05, 11)
        };

        // Act: Invokes the method under test with the arranged parameters.
        service.CreateUser(user);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _logService.Verify(x => x.LogEvent(user.Id, "Create", "User created"), Times.Once);
    }

    [Fact]
    public void UpdateUser_WhenContextReturnsEntity_UpdateCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = SetupUsers().First();
        var updatedUser = new User
        {
            Id = user.Id,
            Forename = "Created",
            Surname = "User",
            Email = "created@user.com",
            IsActive = true,
            DateOfBirth = new DateOnly(1999, 05, 11)
        };

        // Act: Invokes the method under test with the arranged parameters.
        service.UpdateUser(updatedUser);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _dataContext.Verify(x => x.Update(updatedUser), Times.Once);
    }

    [Fact]
    public void UpdateUser_WhenContextReturnsEntity_UpdateLogEventCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = SetupUsers().First();
        var updatedUser = new User
        {
            Id = user.Id,
            Forename = "Created",
            Surname = "User",
            Email = "created@user.com",
            IsActive = true,
            DateOfBirth = new DateOnly(1999, 05, 11)
        };

        // Act: Invokes the method under test with the arranged parameters.
        service.UpdateUser(updatedUser);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _logService.Verify(x => x.LogEvent(user.Id, "Update", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void DeleteUser_WhenContextReturnsEntity_DeleteCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = SetupUsers().First();

        // Act: Invokes the method under test with the arranged parameters.
        service.DeleteUser(user);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _dataContext.Verify(x => x.Delete(user), Times.Once);
    }

    [Fact]
    public void DeleteUser_WhenContextReturnsEntity_DeleteLogEventCalledOnce()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();
        var user = SetupUsers().First();

        // Act: Invokes the method under test with the arranged parameters.
        service.DeleteUser(user);

        // Assert: Verifies that the action of the method under test behaves as expected.
        _logService.Verify(x => x.LogEvent(user.Id, "Delete", "User deleted"), Times.Once);
    }


    private IQueryable<User> SetupUsers(string forename = "Johnny", string surname = "User", string email = "juser@example.com", bool isActive = true, DateOnly dateOfBirth = default)
    {
        var users = new[]
        {
            new User
            {
                Forename = forename,
                Surname = surname,
                Email = email,
                IsActive = isActive,
                DateOfBirth = dateOfBirth
            }
        }.AsQueryable();

        _dataContext
            .Setup(s => s.GetAll<User>())
            .Returns(users);

        return users;
    }

    private readonly Mock<IDataContext> _dataContext = new();
    private readonly Mock<ILogService> _logService = new();
    private UserService CreateService() => new(_dataContext.Object, _logService.Object);
}
