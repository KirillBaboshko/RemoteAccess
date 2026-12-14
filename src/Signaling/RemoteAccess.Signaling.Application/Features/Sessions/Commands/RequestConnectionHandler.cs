using AutoMapper;
using RemoteAccess.Signaling.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Options;
using RemoteAccess.Signaling.Clients.Signaling.Models;
using RemoteAccess.Signaling.Clients.Devices;
using RemoteAccess.Signaling.Domain.Models.Sessions;
using RemoteAccess.Signaling.Domain.Repositories;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;
using RemoteAccess.Common.Security;
using ValidationErrorMessages = RemoteAccess.Signaling.Domain.Exceptions.ValidationErrorMessages;

namespace RemoteAccess.Signaling.Application.Features.Sessions.Commands;

public sealed class RequestConnectionHandler : IRequestHandler<RequestConnectionCommand, SessionModel>
{
    private readonly ISignalingState _state;
    private readonly IMapper _mapper;
    private readonly SessionOptions _options;
    private readonly IDeviceAccessProvider _devices;
    private readonly IRequestLimiter _limiter;

    public RequestConnectionHandler(ISignalingState state, IDeviceAccessProvider devices, IMapper mapper,
        IOptions<SessionOptions> options, IRequestLimiter limiter)
    {
        _state = state;
        _mapper = mapper;
        _options = options.Value;
        _devices = devices;
        _limiter = limiter;
    }

    public async Task<SessionModel> Handle(RequestConnectionCommand request, CancellationToken cancellationToken)
    {
        await _limiter.EnsureAllowedAsync($"connection-user:{request.Caller.UserId:D}", _options.ConnectionRequestsPerUserPerMinute,
            TimeSpan.FromMinutes(1), cancellationToken);
        var token = request.Caller.AccessToken;
        var sourceDeviceId = await _state.GetHostDeviceIdAsync(request.Caller.UserId, request.Caller.ConnectionId, cancellationToken);
        if (sourceDeviceId.HasValue)
        {
            var sourceAccess = await _devices.GetAccess(sourceDeviceId.Value, token, cancellationToken);
            if (sourceAccess?.IsOwner != true)
                throw new SignalingException(ValidationErrorMessages.OwnerRequired, ErrorKind.Forbidden, "device_owner_required");
            await _state.UpdateDeviceStatusAsync(sourceDeviceId.Value, sourceAccess.IsOnline, sourceAccess.StatusVersion,
                sourceAccess.AgentVersion, sourceAccess.IsAgentEnabled, cancellationToken);
            if (!sourceAccess.IsOnline)
                throw new SignalingException(ValidationErrorMessages.DeviceOffline, code: "device_offline");
        }

        var targetAccess = await _devices.GetAccess(request.Request.TargetDeviceId, token, cancellationToken);
        if (targetAccess is null)
            throw new SignalingException(ValidationErrorMessages.DeviceNotFound, ErrorKind.NotFound, "device_not_found");
        if (!targetAccess.IsOnline)
            throw new SignalingException(ValidationErrorMessages.DeviceOffline, code: "device_offline");

        await _state.UpdateDeviceStatusAsync(request.Request.TargetDeviceId, targetAccess.IsOnline, targetAccess.StatusVersion,
            targetAccess.AgentVersion, targetAccess.IsAgentEnabled, cancellationToken);
        var source = new SessionParticipant(request.Caller.UserId, sourceDeviceId, request.Caller.ConnectionId);
        var session = await _state.CreateSessionAsync(source, request.Request.TargetDeviceId, _options.PendingTimeout, cancellationToken);
        return _mapper.Map<SessionModel>(session);
    }
}
