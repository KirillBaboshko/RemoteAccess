using MediatR;
using RemoteAccess.Application.Features.Auth.Models;

namespace RemoteAccess.Application.Features.Auth.Commands;

public sealed record ConfirmEmailCommand(Guid UserId, string Email, Guid TicketId, string Code) : IRequest<AuthResult?>;
