using FluentValidation;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using RemoteAccess.Common.Extensions;
using RemoteAccess.Application.Features.Devices.Queries;
using RemoteAccess.Contracts.Core.Devices;
using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;

namespace RemoteAccess.Api.Grpc.Devices;

[Authorize]
public sealed class DeviceAccessGrpcService : DeviceAccess.DeviceAccessBase
{
    private readonly ISender _sender;
    private readonly IValidator<GetDeviceAccessRequest> _validator;

    public DeviceAccessGrpcService(ISender sender, IValidator<GetDeviceAccessRequest> validator)
    {
        _sender = sender;
        _validator = validator;
    }

    public override async Task<GetDeviceAccessResponse> GetAccess(GetDeviceAccessRequest request, ServerCallContext context)
    {
        await _validator.ValidateAndThrowAsync(request, context.CancellationToken);
        var access = await _sender.Send(new DeviceAccessQuery(Guid.Parse(request.DeviceId),
            context.GetHttpContext().User.GetUserId()), context.CancellationToken);

        if (access is null)
            throw new ApplicationErrorException(ErrorKind.NotFound, ValidationErrorMessages.DeviceNotFound, "device_not_found");

        return new GetDeviceAccessResponse
        {
            IsOwner = access.IsOwner,
            Name = access.Name,
            IsOnline = access.IsOnline,
            StatusVersion = access.StatusVersion,
            AgentVersion = access.AgentVersion,
            IsAgentEnabled = access.IsAgentEnabled
        };
    }

    public override async Task<GetDeviceAccessResponse> AuthenticateAgent(AuthenticateDeviceAgentRequest request, ServerCallContext context)
    {
        await _validator.ValidateAndThrowAsync(new GetDeviceAccessRequest { DeviceId = request.DeviceId }, context.CancellationToken);
        var access = await _sender.Send(new AuthenticateDeviceAgentQuery(Guid.Parse(request.DeviceId),
            context.GetHttpContext().User.GetUserId(), request.DeviceKey), context.CancellationToken);
        return new GetDeviceAccessResponse
        {
            IsOwner = access.IsOwner, Name = access.Name, IsOnline = access.IsOnline,
            StatusVersion = access.StatusVersion, AgentVersion = access.AgentVersion, IsAgentEnabled = access.IsAgentEnabled
        };
    }
}
