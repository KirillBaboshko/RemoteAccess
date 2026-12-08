using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Data.DataProviders.Devices;

public interface IDeviceAvailabilityProvider
{
    Task<IReadOnlyDictionary<Guid, DeviceStatus>> GetAvailability(
        IReadOnlyCollection<Guid> deviceIds, CancellationToken cancellationToken);
}

public sealed class DeviceAvailabilityUnavailableException : ApplicationErrorException
{
    public DeviceAvailabilityUnavailableException(Exception? innerException = null)
        : base(ErrorKind.Unavailable, ValidationErrorMessages.DeviceAvailabilityUnavailable,
            "device_availability_unavailable", innerException) { }
}
