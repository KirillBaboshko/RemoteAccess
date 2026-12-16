using MediatR;
using RemoteAccess.Signaling.Domain.Repositories;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public sealed class WatchDevicesHandler(ISignalingState state) : IRequestHandler<WatchDevicesCommand, Unit>
{
    public async Task<Unit> Handle(WatchDevicesCommand request, CancellationToken cancellationToken)
    {
        await state.WatchDevicesAsync(request.Caller.UserId, request.Caller.ConnectionId,
            request.DeviceIds, cancellationToken);
        return Unit.Value;
    }
}
