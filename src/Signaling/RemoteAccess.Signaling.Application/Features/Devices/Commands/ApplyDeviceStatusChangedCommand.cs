using MediatR;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public sealed record ApplyDeviceStatusChangedCommand(Guid EventId, Guid DeviceId, long StatusVersion, bool IsOnline,
    long AgentVersion, bool IsAgentEnabled)
    : IRequest<Unit>;
