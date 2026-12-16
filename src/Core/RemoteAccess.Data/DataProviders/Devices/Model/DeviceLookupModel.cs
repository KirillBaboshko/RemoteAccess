using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Data.DataProviders.Devices.Model;

public record DeviceLookupModel(Guid Id, string Name, DeviceStatus Status)
{
    public bool IsCanConnected => Status == DeviceStatus.Online;
}
