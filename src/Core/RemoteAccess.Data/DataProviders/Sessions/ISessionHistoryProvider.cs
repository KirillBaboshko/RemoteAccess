using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Data.DataProviders.Sessions.Model;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Data.DataProviders.Sessions;

public interface ISessionHistoryProvider
{
    Task<PagedResult<SessionHistoryModel>> GetHistory(SessionHistoryFilter filter, CancellationToken cancellationToken);
    Task<SessionHistoryModel?> GetById(Guid sessionId, CancellationToken cancellationToken);
}

public sealed class SessionHistoryUnavailableException(Exception innerException)
    : ApplicationErrorException(ErrorKind.Unavailable, ValidationErrorMessages.HistoryUnavailable,
        "session_history_unavailable", innerException);
