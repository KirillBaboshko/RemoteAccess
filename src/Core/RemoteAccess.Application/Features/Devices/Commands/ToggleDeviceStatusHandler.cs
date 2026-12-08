using MediatR;
using RemoteAccess.Common.Data;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Models.Ecxeptions;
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
            ?? throw new InvalidOperationException(ValidationErrorMessages.DeviceRemovedDuringStatusUpdate);
        var previousVersion = device.StatusVersion;
        device.ToggleStatus();
        if (device.StatusVersion != previousVersion)
            await _publisher.PublishStatusChanged(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return device.Status;
    }
}
