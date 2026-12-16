using MediatR;

namespace RemoteAccess.Application.Features.Devices.Commands;

public record RevokeDeviceAgentCommand(Guid DeviceId, Guid UserId) : IRequest<Unit>;
