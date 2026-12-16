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
        var ownerId = new UserId(request.DeviceInfo.OwnerId);
        var existing = await _devicesRepository.GetByRegistrationId(ownerId.Value, request.DeviceInfo.RegistrationId, cancellationToken);
        if (existing is not null) return RegistrationResult(existing, request.DeviceInfo);

        await _limiter.EnsureAllowedAsync($"device-register:{ownerId.Value:D}", _options.RegistrationsPerMinute,
            TimeSpan.FromMinutes(1), cancellationToken);

        var device = new Device(ownerId, request.DeviceInfo.Name, request.DeviceInfo.PlatformType,
            request.DeviceInfo.RegistrationId, DeviceKey.Hash(request.DeviceInfo.DeviceKey));
        await _devicesRepository.CreateDevice(device, cancellationToken);
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DeviceRegistrationAlreadyExistsException)
        {
            existing = await _devicesRepository.GetByRegistrationId(ownerId.Value, request.DeviceInfo.RegistrationId, cancellationToken);
            if (existing is null) throw;
            return RegistrationResult(existing, request.DeviceInfo);
        }
        return new DeviceRegistrationResult(device.Id.Value, ownerId.Value);
    }

    private static DeviceRegistrationResult RegistrationResult(Device device, DeviceInfo info)
    {
        if (device.Name != info.Name || device.PlatformType != info.PlatformType
            || !DeviceKey.Matches(info.DeviceKey, device.AgentKeyHash))
            throw new ApplicationErrorException(ErrorKind.Conflict, ValidationErrorMessages.DeviceRegistrationConflict,
                "device_registration_conflict");
        return new DeviceRegistrationResult(device.Id.Value, device.OwnerId.Value);
    }
}
