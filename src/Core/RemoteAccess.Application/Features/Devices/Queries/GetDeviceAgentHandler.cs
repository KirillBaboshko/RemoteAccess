using MediatR;
using RemoteAccess.Data.DataProviders.Devices;
using RemoteAccess.Data.DataProviders.Devices.Model;

namespace RemoteAccess.Application.Features.Devices.Queries;

public sealed class GetDeviceAgentHandler(IDeviceDataProvider devices) : IRequestHandler<DeviceAgentQuery, DeviceAgentModel?>
{
    public Task<DeviceAgentModel?> Handle(DeviceAgentQuery request, CancellationToken cancellationToken) =>
        devices.GetDeviceAgent(request.DeviceId, request.UserId, cancellationToken);
}
