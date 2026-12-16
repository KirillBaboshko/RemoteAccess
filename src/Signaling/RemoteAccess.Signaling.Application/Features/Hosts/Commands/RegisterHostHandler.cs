using MediatR;
using RemoteAccess.Signaling.Clients.Devices;
using RemoteAccess.Signaling.Domain.Models.Sessions;
using RemoteAccess.Signaling.Domain.Repositories;
using RemoteAccess.Signaling.Domain.Exceptions;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Signaling.Application.Features.Hosts.Commands;

public sealed class RegisterHostHandler : IRequestHandler<RegisterHostCommand, Unit>
{
    private readonly ISignalingState _state;
    private readonly IDeviceAccessProvider _devices;

    public RegisterHostHandler(ISignalingState state, IDeviceAccessProvider devices)
    {
        _state = state;
        _devices = devices;
    }

    public async Task<Unit> Handle(RegisterHostCommand request, CancellationToken cancellationToken)
    {
        var access = await _devices.AuthenticateAgent(request.DeviceId, request.DeviceKey, request.Caller.AccessToken, cancellationToken);
        if (access?.IsOwner != true || !access.IsAgentEnabled)
            throw new SignalingException(ValidationErrorMessages.DeviceAgentRejected, ErrorKind.Forbidden, "device_agent_rejected");
        await _state.UpdateDeviceStatusAsync(request.DeviceId, access.IsOnline, access.StatusVersion,
            access.AgentVersion, access.IsAgentEnabled, cancellationToken);
        await _state.RegisterHostAsync(new SessionParticipant(request.Caller.UserId, request.DeviceId, request.Caller.ConnectionId),
            access.AgentVersion, cancellationToken);
        return Unit.Value;
    }
}
