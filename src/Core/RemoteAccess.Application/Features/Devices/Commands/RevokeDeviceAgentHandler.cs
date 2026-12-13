using MediatR;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Devices;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class RevokeDeviceAgentHandler(IDevicesRepository devices, IUnitOfWork unitOfWork, IDeviceStatusPublisher publisher)
    : IRequestHandler<RevokeDeviceAgentCommand, Unit>
{
    public async Task<Unit> Handle(RevokeDeviceAgentCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetDeviceById(new DeviceId(request.DeviceId), cancellationToken);
        if (device is null || device.OwnerId.Value != request.UserId)
            throw new ApplicationErrorException(ErrorKind.NotFound, ValidationErrorMessages.DeviceNotFound, "device_not_found");
        var version = device.StatusVersion;
        device.RevokeAgent();
        if (device.StatusVersion != version)
        {
            await publisher.PublishStatusChanged(device, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        return Unit.Value;
    }
}
