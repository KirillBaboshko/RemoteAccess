using RemoteAccess.Signaling.Clients.Ice.Models;

namespace RemoteAccess.Signaling.Clients.Ice;

public interface IIceConfigurationProvider
{
    Task<IceConfigurationModel> GetConfigurationAsync(Guid userId, CancellationToken cancellationToken);
}
