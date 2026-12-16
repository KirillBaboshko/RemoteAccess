using MediatR;
using RemoteAccess.Signaling.Application.Features.Devices.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RemoteAccess.Common.Extensions;
using RemoteAccess.Signaling.Application.Features.Hosts.Commands;
using RemoteAccess.Signaling.Application.Features.Ice.Queries;
using RemoteAccess.Signaling.Application.Features.Sessions.Commands;
using RemoteAccess.Signaling.Application.Features.Sessions.Queries;
using RemoteAccess.Signaling.Application.Models;
using RemoteAccess.Signaling.Domain.Exceptions;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using RemoteAccess.Signaling.Application.Features.WebRtc.Commands;
using RemoteAccess.Signaling.Application.Features.WebRtc.Models;
using RemoteAccess.Signaling.Clients.Signaling;
using RemoteAccess.Signaling.Clients.Ice.Models;
using RemoteAccess.Signaling.Clients.Signaling.Models;
using ApplicationErrorException = RemoteAccess.Common.Errors.ApplicationErrorException;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Signaling.Api.Hubs;

[Authorize]
public sealed class SignalingHub : Hub<ISignalingClient>
{
    private readonly ISender _sender;

    public SignalingHub(ISender sender) => _sender = sender;

    public override async Task OnConnectedAsync()
    {
        await _sender.Send(new ConnectClientCommand(GetCaller()), Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            await _sender.Send(new DisconnectClientCommand(Context.ConnectionId));
        }
        finally
        {
            await base.OnDisconnectedAsync(exception);
        }
    }

    public async Task RegisterHost(Guid deviceId, string deviceKey) =>
        await _sender.Send(new RegisterHostCommand(GetCaller(), deviceId, deviceKey), Context.ConnectionAborted);

    public async Task WatchDevices(Guid[] deviceIds) =>
        await _sender.Send(new WatchDevicesCommand(GetCaller(), deviceIds), Context.ConnectionAborted);

    public Task<IceConfigurationModel> GetIceConfiguration() =>
        _sender.Send(new GetIceConfigurationQuery(GetCaller()), Context.ConnectionAborted);

    public Task<SessionModel> RequestConnection(ConnectionRequest request) =>
        _sender.Send(new RequestConnectionCommand(GetCaller(), request), Context.ConnectionAborted);

    public Task<SessionModel> RespondToRequest(Guid sessionId, bool accepted) =>
        _sender.Send(new RespondToRequestCommand(GetCaller(), sessionId, accepted), Context.ConnectionAborted);

    public Task<SessionModel> EndSession(Guid sessionId) =>
        _sender.Send(new EndSessionCommand(GetCaller(), sessionId), Context.ConnectionAborted);

    public Task<SessionModel> GetSession(Guid sessionId) =>
        _sender.Send(new GetSessionQuery(GetCaller(), sessionId), Context.ConnectionAborted);

    public async Task SendOffer(SessionDescriptionMessage offer) =>
        await _sender.Send(new SendOfferCommand(GetCaller(), offer), Context.ConnectionAborted);

    public async Task SendAnswer(SessionDescriptionMessage answer) =>
        await _sender.Send(new SendAnswerCommand(GetCaller(), answer), Context.ConnectionAborted);

    public async Task SendIceCandidate(IceCandidateMessage candidate) =>
        await _sender.Send(new SendIceCandidateCommand(GetCaller(), candidate), Context.ConnectionAborted);

    public Task<SessionModel> ReportConnectionState(ConnectionStateMessage message) =>
        _sender.Send(new ReportConnectionStateCommand(GetCaller(), message), Context.ConnectionAborted);

    private SignalingCaller GetCaller()
    {
        if (!Context.User.TryGetNonEmptyUserId(out var userId))
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.UserRequired);

        var http = Context.GetHttpContext();
        var header = http?.Request.Headers.Authorization.ToString();
        var token = header?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true
            ? header[7..]
            : http?.Request.Query["access_token"].ToString();
        if (string.IsNullOrWhiteSpace(token))
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.TokenRequired);

        return new SignalingCaller(userId, Context.ConnectionId, token);
    }
}
