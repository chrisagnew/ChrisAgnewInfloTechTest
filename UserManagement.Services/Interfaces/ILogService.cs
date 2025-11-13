using System.Collections.Generic;
using UserManagement.Models;

namespace UserManagement.Services.Domain.Interfaces;

public interface ILogService
{
    IEnumerable<Log> GetAll();
    IEnumerable<Log> GetAllLogsByUserId(long userId);
    Log? GetByLogId(long logId);
    void LogEvent(long userId, string action, string eventInformation);
}
