using MediatR;
using RemoteAccess.Data.DataProviders.Devices.Model;

namespace RemoteAccess.Application.Features.Devices.Queries;

public record AuthenticateDeviceAgentQuery(Guid DeviceId, Guid UserId, string DeviceKey) : IRequest<DeviceAccessModel>;
