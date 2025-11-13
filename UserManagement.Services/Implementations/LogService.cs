using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;

namespace UserManagement.Services.Domain.Implementations;

public class LogService(IDataContext dataAccess) : ILogService
{
    private readonly IDataContext _dataAccess = dataAccess;

    /// <summary>
    /// Return all logs
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Log> GetAll() => _dataAccess.GetAll<Log>();

    /// <summary>
    /// Return all logs for user by userId
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public IEnumerable<Log> GetAllLogsByUserId(long userId)
        => _dataAccess.GetAll<Log>().Where(x => x.UserId == userId);

    /// <summary>
    /// Return logs by logId
    /// </summary>
    /// <param name="logId"></param>
    /// <returns></returns>
    public Log? GetByLogId(long logId)
        => _dataAccess.GetAll<Log>().FirstOrDefault(x => x.Id == logId);

    /// <summary>
    /// Log new event
    /// </summary>
    /// <param name="userId, action, eventInformation"></param>
    /// <returns></returns>
    public void LogEvent(long userId, string action, string eventInformation)
    {
        var log = new Log
        {
            UserId = userId,
            Action = action,
            EventInformation = eventInformation
        };
        _dataAccess.Create(log);
    }
}
