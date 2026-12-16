using MediatR;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Devices;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class SetDeviceStatusHandler(IDevicesRepository devices, IUnitOfWork unitOfWork, IDeviceStatusPublisher publisher)
    : IRequestHandler<SetDeviceStatusCommand, DeviceStatus>
{
    public async Task<DeviceStatus> Handle(SetDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetDeviceById(new DeviceId(request.DeviceId), cancellationToken);
        if (device is null || device.OwnerId.Value != request.UserId)
            throw new ApplicationErrorException(ErrorKind.NotFound, ValidationErrorMessages.DeviceNotFound, "device_not_found");
        var version = device.StatusVersion;
        device.SetStatus(request.Device.Status!.Value);
        if (device.StatusVersion != version)
        {
            await publisher.PublishStatusChanged(device, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        return device.Status;
    }
}
