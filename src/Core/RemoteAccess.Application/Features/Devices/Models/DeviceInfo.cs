using RemoteAccess.Domain.Models.Devices;

namespace RemoteAccess.Application.Features.Devices.Models
{
    public class DeviceInfo
    {
        public Guid OwnerId { get; init; }
        public Guid RegistrationId { get; init; }
        public string DeviceKey { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public PlatformType PlatformType { get; init; }

    }
}
