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

    public IEnumerable<Log> GetAll() => _dataAccess.GetAll<Log>();

    public IEnumerable<Log> GetAllLogsByUserId(long userId)
        => _dataAccess.GetAll<Log>().Where(x => x.UserId == userId);

    public Log? GetByLogId(long logId)
        => _dataAccess.GetAll<Log>().FirstOrDefault(x => x.Id == logId);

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
