using MediatR;
using RemoteAccess.Signaling.Domain.Repositories;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public sealed class ApplyDeviceStatusChangedHandler(ISignalingState state)
    : IRequestHandler<ApplyDeviceStatusChangedCommand, Unit>
{
    public async Task<Unit> Handle(ApplyDeviceStatusChangedCommand request, CancellationToken cancellationToken)
    {
        await state.UpdateDeviceStatusAsync(request.DeviceId, request.IsOnline, request.StatusVersion,
            request.AgentVersion, request.IsAgentEnabled, cancellationToken);
        return Unit.Value;
    }
}
