using MediatR;
using RemoteAccess.Contracts.Notification;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed record DeliverEmailCodeCommand(DeliverEmailCode Request) : IRequest<Unit>;
