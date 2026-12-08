using System.Data.Common;

namespace RemoteAccess.Common.EntityFrameworkCore.Data;

public static class DatabaseExceptionExtensions
{
    public static bool IsDatabaseUnavailable(this Exception? error)
    {
        for (var current = error; current is not null; current = current.InnerException)
        {
            if (current is DbException { IsTransient: true }) return true;
        }
        return false;
    }
}
