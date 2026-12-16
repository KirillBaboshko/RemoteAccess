using MediatR;
using RemoteAccess.Signaling.Application.Models;

namespace RemoteAccess.Signaling.Application.Features.Devices.Commands;

public record WatchDevicesCommand(SignalingCaller Caller, Guid[] DeviceIds) : IRequest<Unit>;
