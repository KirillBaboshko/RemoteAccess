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

namespace RemoteAccess.Signaling.Application.Features.Sessions.Commands;

public sealed class RequestConnectionHandler : IRequestHandler<RequestConnectionCommand, SessionModel>
{
    private readonly ISignalingState _state;
    private readonly IMapper _mapper;
    private readonly SessionOptions _options;
    private readonly IDeviceAccessProvider _devices;

    public RequestConnectionHandler(ISignalingState state, IDeviceAccessProvider devices, IMapper mapper,
        IOptions<SessionOptions> options)
    {
        _state = state;
        _mapper = mapper;
        _options = options.Value;
        _devices = devices;
    }

    public async Task<SessionModel> Handle(RequestConnectionCommand request, CancellationToken cancellationToken)
    {
        var token = request.Caller.AccessToken;
        var sourceAccess = await _devices.GetAccess(request.Request.SourceDeviceId, token, cancellationToken);
        if (sourceAccess?.IsOwner != true)
            throw new SignalingException(ValidationErrorMessages.OwnerRequired, ErrorKind.Forbidden, "device_owner_required");
        if (!sourceAccess.IsOnline)
            throw new SignalingException(ValidationErrorMessages.DeviceOffline, code: "device_offline");

        var targetAccess = await _devices.GetAccess(request.Request.TargetDeviceId, token, cancellationToken);
        if (targetAccess is null)
            throw new SignalingException(ValidationErrorMessages.DeviceNotFound, ErrorKind.NotFound, "device_not_found");
        if (!targetAccess.IsOnline)
            throw new SignalingException(ValidationErrorMessages.DeviceOffline, code: "device_offline");

        await _state.UpdateDeviceStatusAsync(request.Request.SourceDeviceId, sourceAccess.IsOnline, sourceAccess.StatusVersion, cancellationToken);
        await _state.UpdateDeviceStatusAsync(request.Request.TargetDeviceId, targetAccess.IsOnline, targetAccess.StatusVersion, cancellationToken);
        var source = new SessionParticipant(request.Caller.UserId, request.Request.SourceDeviceId, request.Caller.ConnectionId);
        var session = await _state.CreateSessionAsync(source, request.Request.TargetDeviceId, _options.PendingTimeout, cancellationToken);
        return _mapper.Map<SessionModel>(session);
    }
}
