using MediatR;
using RemoteAccess.Application.Features.Users.Models;

namespace RemoteAccess.Application.Features.Users.Commands;

public sealed record ConfirmEmailCommand(Guid UserId, string Email, Guid TicketId, string Code) : IRequest<AuthResult?>;
