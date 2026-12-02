using MediatR;
using RemoteAccess.Application.Features.Auth.Models;

namespace RemoteAccess.Application.Features.Auth.Commands;

/// <summary>
/// Команда регистрации пользователя
/// </summary>
public class RegisterUserCommand: IRequest<EmailConfirmationRequired>
{ 
    public AuthDataInfo DataInfo { get; init; }
    public RegisterUserCommand(AuthDataInfo dataInfo)
    {
        DataInfo = dataInfo;
    }
}

