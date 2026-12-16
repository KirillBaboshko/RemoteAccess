using MediatR;
using RemoteAccess.Common.Errors;
using RemoteAccess.Common.Security;
using RemoteAccess.Data.DataProviders.Devices.Model;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Repositories;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Application.Features.Devices.Queries;

public sealed class AuthenticateDeviceAgentHandler(IDevicesRepository devices)
    : IRequestHandler<AuthenticateDeviceAgentQuery, DeviceAccessModel>
{
    public async Task<DeviceAccessModel> Handle(AuthenticateDeviceAgentQuery request, CancellationToken cancellationToken)
    {
        var device = await devices.GetDeviceById(new DeviceId(request.DeviceId), cancellationToken);
        if (device is null || device.OwnerId.Value != request.UserId || !DeviceKey.Matches(request.DeviceKey, device.AgentKeyHash))
            throw new ApplicationErrorException(ErrorKind.Forbidden, ValidationErrorMessages.DeviceAgentRejected, "device_agent_rejected");
        return new DeviceAccessModel(true, device.Name, device.Status == DeviceStatus.Online,
            device.StatusVersion, device.AgentVersion, device.IsAgentEnabled);
    }
}
