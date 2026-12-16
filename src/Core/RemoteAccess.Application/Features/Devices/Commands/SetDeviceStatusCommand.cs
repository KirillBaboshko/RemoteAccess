using MediatR;
using RemoteAccess.Application.Features.Devices.Models;
using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Application.Features.Devices.Commands;

public record SetDeviceStatusCommand(Guid DeviceId, Guid UserId, SetDeviceStatusRequest Device) : IRequest<DeviceStatus>;
