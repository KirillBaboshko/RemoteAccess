using MediatR;
using RemoteAccess.Contracts.Notification;

namespace RemoteAccess.Notification.Application.Features.Email.Commands;

public sealed record VerifyEmailCodeCommand(VerifyEmailCode Request) : IRequest<EmailCodeStatus>;
