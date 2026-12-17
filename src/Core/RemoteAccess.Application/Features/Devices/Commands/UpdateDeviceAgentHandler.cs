using MediatR;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Common.Security;
using RemoteAccess.Data.DataProviders.Devices.Model;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Devices;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class UpdateDeviceAgentHandler(IDevicesRepository devices, IUnitOfWork unitOfWork,
    IDeviceStatusPublisher publisher, IRequestLimiter limiter, IOptions<DeviceSecurityOptions> options)
    : IRequestHandler<UpdateDeviceAgentCommand, DeviceAgentModel>
{
    public async Task<DeviceAgentModel> Handle(UpdateDeviceAgentCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetDeviceById(new DeviceId(request.DeviceId), cancellationToken);
        if (device is null || device.OwnerId.Value != request.UserId)
            throw new ApplicationErrorException(ErrorKind.NotFound, ValidationErrorMessages.DeviceNotFound, "device_not_found");

        await limiter.EnsureAllowedAsync($"device-credentials:{request.UserId:D}", options.Value.AgentCredentialUpdatesPerMinute,
            TimeSpan.FromMinutes(1), cancellationToken);

        var credentials = request.Credentials;
        var credentialsUnchanged = device.RegistrationId == credentials.RegistrationId
            && DeviceKey.Matches(credentials.DeviceKey, device.AgentKeyHash);

        if (credentialsUnchanged)
            return new(device.Id.Value, device.RegistrationId, device.AgentVersion, device.IsAgentEnabled);

        if (device.AgentVersion != credentials.ExpectedAgentVersion)
            throw new ApplicationErrorException(ErrorKind.Conflict, ValidationErrorMessages.DeviceAgentVersionConflict,
                "device_agent_version_conflict");

        device.UpdateAgentCredentials(credentials.RegistrationId, DeviceKey.Hash(credentials.DeviceKey));
        await publisher.PublishStatusChanged(device, cancellationToken);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DeviceRegistrationAlreadyExistsException)
        {
            throw new ApplicationErrorException(ErrorKind.Conflict, ValidationErrorMessages.DeviceRegistrationConflict,
                "device_registration_conflict");
        }

        return new(device.Id.Value, device.RegistrationId, device.AgentVersion, device.IsAgentEnabled);
    }
}
