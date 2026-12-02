using RemoteAccess.Common.EntityFrameworkCore.Data;
using RemoteAccess.Common.Data;
using Microsoft.EntityFrameworkCore;
using RemoteAccess.Signaling.Domain.Models.Sessions;
using RemoteAccess.Signaling.Domain.Repositories;
using RemoteAccess.Signaling.Infrastructure.Database;

namespace RemoteAccess.Signaling.Infrastructure.Repositories;

public sealed class SessionHistoryRepository : RepositoryBase<SessionHistory, SessionId, Guid>, ISessionHistoryRepository
{
    private readonly DbSet<SessionHistory> _history;

    public SessionHistoryRepository(SignalingDbContext context) : base(context) => _history = context.Set<SessionHistory>();

    public async Task SaveAsync(RemoteSession session, CancellationToken cancellationToken)
    {
        var id = new SessionId(session.Id);
        var history = _history.Local.FirstOrDefault(item => item.Id == id)
            ?? await InternalGetByIdAsync(id, cancellationToken);
        if (history is null)
            InternalCreate(new SessionHistory(session));
        else
            history.Apply(session);
    }
}
