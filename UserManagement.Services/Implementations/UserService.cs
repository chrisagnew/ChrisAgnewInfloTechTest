using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;

namespace UserManagement.Services.Domain.Implementations;

public class UserService(IDataContext dataAccess, ILogService logService) : IUserService
{
    private readonly IDataContext _dataAccess = dataAccess;
    private readonly ILogService _logService = logService;

    /// <summary>
    /// Return users by active state
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public IEnumerable<User> FilterByActive(bool isActive)
        => _dataAccess.GetAll<User>().Where(x => x.IsActive == isActive);

    /// <summary>
    /// Return all users
    /// </summary>
    /// <returns></returns>
    public IEnumerable<User> GetAll() => _dataAccess.GetAll<User>();

    /// <summary>
    /// Return user by userId
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public User? GetByUserId(long userId)
        => _dataAccess.GetAll<User>().FirstOrDefault(x => x.Id == userId);

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="newUser"></param>
    /// <returns></returns>
    public void CreateUser(User newUser)
    {
        var user = new User
        {
            Forename = newUser.Forename,
            Surname = newUser.Surname,
            Email = newUser.Email,
            IsActive = newUser.IsActive,
            DateOfBirth = newUser.DateOfBirth
        };

        _dataAccess.Create(user);
        _logService.LogEvent(user.Id, "Create", "User created");
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="updateUser"></param>
    /// <returns></returns>
    public void UpdateUser(User updateUser)
    {
        var previousUser = _dataAccess.GetAll<User>().AsNoTracking().First(x => x.Id == updateUser.Id);
        _dataAccess.Update(updateUser);
        _logService.LogEvent(updateUser.Id, "Update", UpdatedValues(previousUser, updateUser));
    }

    /// <summary>
    /// Delete an existing user
    /// </summary>
    /// <param name="deleteUser"></param>
    /// <returns></returns>
    public void DeleteUser(User deleteUser)
    {
        var user = _dataAccess.GetAll<User>().First(x => x.Id == deleteUser.Id);
        _dataAccess.Delete(user);
        _logService.LogEvent(deleteUser.Id, "Delete", "User deleted");
    }

    private string UpdatedValues(User previousUser, User currentUser)
    {
        var updatedValues = new List<string>();

        if (previousUser.Forename != currentUser.Forename)
        {
            updatedValues.Add(UpdateLogFormatter("Forename", previousUser.Forename, currentUser.Forename));
        }

        if (previousUser.Surname != currentUser.Surname)
        {
            updatedValues.Add(UpdateLogFormatter("Surname", previousUser.Surname, currentUser.Surname));
        }

        if (previousUser.Email != currentUser.Email)
        {
            updatedValues.Add(UpdateLogFormatter("Email", previousUser.Email, currentUser.Email));
        }

        if (previousUser.IsActive != currentUser.IsActive)
        {
            updatedValues.Add(UpdateLogFormatter(
                "IsActive", previousUser.IsActive.ToString(), currentUser.IsActive.ToString()));
        }

        if (previousUser.DateOfBirth != currentUser.DateOfBirth)
        {
            updatedValues.Add(UpdateLogFormatter(
                "DateOfBirth", previousUser.DateOfBirth.ToString(), currentUser.DateOfBirth.ToString()));
        }
        return string.Join("\n", updatedValues);
    }

    private string UpdateLogFormatter(string fieldName, string previousValue, string currentValue)
    {
        return $"Update event on '{fieldName}'. Changed from '{previousValue}' to '{currentValue}'";
    }
}
