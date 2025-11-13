using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Controllers;
using UserManagement.Web.Models.Users;

namespace UserManagement.Web.Tests;

public class UserControllerTests
{
    [Fact]
    public void Users_WhenServiceReturnsUsers_ModelMustContainUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.Users();
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        model
            .Should().BeOfType<UserListViewModel>()
            .Which.Items.Should().BeEquivalentTo(users);
    }

    [Fact]
    public void ListByActive_WhenServiceReturnsUsers_ModelMustContainUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers(isActive: true);

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ListByActive(true);
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<UserListViewModel>();
    }

    [Fact]
    public void ListByInactive_WhenServiceReturnsUsers_ModelMustContainUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers(isActive: false);

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ListByActive(false);
        var model = ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<UserListViewModel>();
    }

    [Fact]
    public void GetUserView_WhenUserExists_ViewResultReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers().First();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ViewUser(users.Id);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
    }

    [Fact]
    public void GetUserView_WhenUserDoesNotExist_ViewResultErrorReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.ViewUser(99);
        var model =  ((ViewResult)result).Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<UserListViewModel>();
        ((UserListViewModel)model).Error.Should().Be("Invalid User.");
    }

    [Fact]
    public void EditUserView_WhenServiceReturns_ViewResultReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers().First();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.EditUser(users.Id);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
    }

    [Fact]
    public void EditUserView_WhenUserDoesNotExist_ViewResultErrorReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.EditUser(99);
        var model =  result.Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<UserListViewModel>();
        ((UserListViewModel)model).Error.Should().Be("Invalid User.");
    }

    [Fact]
    public void DeleteUserView_WhenServiceReturns_ViewResultReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers().First();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.DeleteUser(users.Id);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
    }

    [Fact]
    public void DeleteUserView_WhenUserDoesNotExist_ViewResultErrorReturned()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.DeleteUser(99);
        var model =  result.Model;

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<ViewResult>();
        model.Should().BeOfType<UserListViewModel>();
        ((UserListViewModel)model).Error.Should().Be("Invalid User.");
    }

    [Fact]
    public void CreateUser_WhenServiceReturns_VerifyUserCreatedAndRedirectsToUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();

        var userModel = new UserListItemViewModel
        {
            Id = 2,
            Forename = "New",
            Surname = "User",
            Email = "newUser@.com",
            IsActive = true,
            DateOfBirth = new DateOnly(1980, 08, 12)
        };

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.CreateUser(userModel);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<RedirectToActionResult>();
        ((RedirectToActionResult)result).ActionName.Should().Be(nameof(controller.Users));
    }

    [Fact]
    public void UpdateUser_WhenServiceReturns_VerifyUserUpdatedAndRedirectsToUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers().First();

        var userModel = new UserListItemViewModel
        {
            Id = users.Id,
            Forename = "Updated",
            Surname = "User",
            Email = "Updated@user.com",
            IsActive = true,
            DateOfBirth = new DateOnly(1980, 08, 12)
        };

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.UpdateUser(userModel);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<RedirectToActionResult>();
        ((RedirectToActionResult)result).ActionName.Should().Be(nameof(controller.Users));
    }

    [Fact]
    public void DeleteUser_WhenServiceReturns_VerifyUserDeletedAndRedirectsToUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SeedUsers().First();
        var userModel = new UserListItemViewModel
        {
            Id = users.Id,
            Forename = users.Forename,
            Surname = users.Surname,
            Email = users.Email,
            IsActive = users.IsActive,
            DateOfBirth = users.DateOfBirth
        };

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.DeleteUser(userModel);

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Should().BeOfType<RedirectToActionResult>();
        ((RedirectToActionResult)result).ActionName.Should().Be(nameof(controller.Users));
    }


    private IQueryable<User> SeedUsers(string forename = "Johnny", string surname = "User", string email = "juser@example.com", bool isActive = true, DateOnly dateOfBirth = default)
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

        _userService
            .Setup(s => s.GetAll())
            .Returns(users);

        return users;
    }

    private IQueryable<Log> SeedLogs(long userId = 1, string action = "testEvent",
        string eventInformation = "testEventInformation", DateTime timeStamp = default)
    {
        var logs = new[]
        {
            new Log
            {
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

    private readonly Mock<IUserService> _userService = new();
    private readonly Mock<ILogService> _logService = new();
    private UsersController CreateController() => new(_userService.Object, _logService.Object);
}
