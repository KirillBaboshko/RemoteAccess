using MediatR;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed record ResendEmailCodeCommand(Guid UserId, string Email) : IRequest;
