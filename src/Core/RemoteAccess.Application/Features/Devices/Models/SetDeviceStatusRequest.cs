using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Application.Features.Devices.Models;

public record SetDeviceStatusRequest(DeviceStatus? Status);
