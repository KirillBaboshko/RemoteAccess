using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Domain.Services.Devices;

public interface IDeviceStatusPublisher
{
    Task PublishStatusChanged(Device device, CancellationToken cancellationToken);
}
