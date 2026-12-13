using RemoteAccess.Data.DataProviders.Devices.Model;

namespace RemoteAccess.Data.DataProviders.Devices
{
    public interface IDeviceDataProvider
    {
        Task<List<DeviceModel>> GetDevicesByOwnerId(Guid ownerId, CancellationToken cancellationToken);
        Task<List<DeviceLookupModel>> SearchDevices(Guid deviceId, int page, int pageSize, CancellationToken cancellationToken);
        Task<DeviceAccessModel?> GetDeviceAccess(Guid deviceId, Guid userId, CancellationToken cancellationToken);
    }
}
