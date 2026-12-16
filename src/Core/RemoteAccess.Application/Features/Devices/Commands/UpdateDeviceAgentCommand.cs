using MediatR;
using RemoteAccess.Application.Features.Devices.Models;
using RemoteAccess.Data.DataProviders.Devices.Model;

namespace RemoteAccess.Application.Features.Devices.Commands;

public record UpdateDeviceAgentCommand(Guid DeviceId, Guid UserId, DeviceAgentCredentialsRequest Credentials) : IRequest<DeviceAgentModel>;
