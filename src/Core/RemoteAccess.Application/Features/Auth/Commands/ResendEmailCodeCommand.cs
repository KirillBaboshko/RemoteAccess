using MediatR;

namespace RemoteAccess.Application.Features.Users.Commands;

public sealed record ResendEmailCodeCommand(Guid UserId, string Email) : IRequest;
