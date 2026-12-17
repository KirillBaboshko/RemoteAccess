using MediatR;
using RemoteAccess.Application.Features.Devices.Models;
using RemoteAccess.Common.Data;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Common.Security;
using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using Microsoft.Extensions.Options;
using RemoteAccess.Domain.Services.Devices;

namespace RemoteAccess.Application.Features.Devices.Commands;

public class AppendDeviceHandler : IRequestHandler<AppendDeviceCommand, DeviceRegistrationResult>
{
    private readonly IDevicesRepository _devicesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRequestLimiter _limiter;
    private readonly DeviceSecurityOptions _options;

    public AppendDeviceHandler(IDevicesRepository devicesRepository, IUnitOfWork unitOfWork,
        IRequestLimiter limiter, IOptions<DeviceSecurityOptions> options)
    {
        _devicesRepository = devicesRepository;
        _unitOfWork = unitOfWork;
        _limiter = limiter;
        _options = options.Value;
    }

    public async Task<DeviceRegistrationResult> Handle(AppendDeviceCommand request, CancellationToken cancellationToken)
    {
        var deviceInfo = request.DeviceInfo;
        var ownerId = new UserId(deviceInfo.OwnerId);
        var registeredDevice = await _devicesRepository.GetByRegistrationId(
            ownerId.Value, deviceInfo.RegistrationId, cancellationToken);
        if (registeredDevice is not null)
            return GetExistingRegistrationResult(registeredDevice, deviceInfo);

        await _limiter.EnsureAllowedAsync($"device-register:{ownerId.Value:D}", _options.RegistrationsPerMinute,
            TimeSpan.FromMinutes(1), cancellationToken);

        var device = new Device(ownerId, deviceInfo.Name, deviceInfo.PlatformType,
            deviceInfo.RegistrationId, DeviceKey.Hash(deviceInfo.DeviceKey));
        await _devicesRepository.CreateDevice(device, cancellationToken);
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DeviceRegistrationAlreadyExistsException)
        {
            registeredDevice = await _devicesRepository.GetByRegistrationId(
                ownerId.Value, deviceInfo.RegistrationId, cancellationToken);
            if (registeredDevice is null)
                throw;

            return GetExistingRegistrationResult(registeredDevice, deviceInfo);
        }

        return new DeviceRegistrationResult(device.Id.Value, ownerId.Value);
    }

    private static DeviceRegistrationResult GetExistingRegistrationResult(Device device, DeviceInfo deviceInfo)
    {
        if (device.Name != deviceInfo.Name || device.PlatformType != deviceInfo.PlatformType
            || !DeviceKey.Matches(deviceInfo.DeviceKey, device.AgentKeyHash))
            throw new ApplicationErrorException(ErrorKind.Conflict, ValidationErrorMessages.DeviceRegistrationConflict,
                "device_registration_conflict");

        return new DeviceRegistrationResult(device.Id.Value, device.OwnerId.Value);
    }
}
