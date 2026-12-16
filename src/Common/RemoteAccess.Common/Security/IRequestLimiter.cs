namespace RemoteAccess.Common.Security;

public interface IRequestLimiter
{
    Task EnsureAllowedAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken);
}
