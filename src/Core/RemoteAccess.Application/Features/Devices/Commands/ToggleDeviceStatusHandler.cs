using MediatR;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using RemoteAccess.Domain.Models.Devices;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Devices;

namespace RemoteAccess.Application.Features.Devices.Commands;

public sealed class ToggleDeviceStatusHandler : IRequestHandler<ToggleDeviceStatusCommand, DeviceStatus>
{
    private readonly IDevicesRepository _devicesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDeviceStatusPublisher _publisher;

    public ToggleDeviceStatusHandler(IDevicesRepository devicesRepository, IUnitOfWork unitOfWork,
        IDeviceStatusPublisher publisher)
    {
        _devicesRepository = devicesRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task<DeviceStatus> Handle(ToggleDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        var device = await _devicesRepository.GetDeviceById(new DeviceId(request.Device.DeviceId), cancellationToken)
            ?? throw new ApplicationErrorException(ErrorKind.NotFound, ValidationErrorMessages.DeviceRemovedDuringStatusUpdate,
                "device_not_found");
        var previousVersion = device.StatusVersion;
        device.ToggleStatus();
        if (device.StatusVersion != previousVersion)
            await _publisher.PublishStatusChanged(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return device.Status;
    }
}
