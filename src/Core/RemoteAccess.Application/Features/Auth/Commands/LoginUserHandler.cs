using MediatR;
using Microsoft.AspNetCore.Identity;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Application.Features.Auth.Models;
using RemoteAccess.Data.DataProviders.Users.Model;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Token;
using AutoMapper;

namespace RemoteAccess.Application.Features.Auth.Commands;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, LoginResult>
{
    private readonly IUsersRepository _usersRepository;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IMapper _mapper;

    private readonly IPasswordHasher<User> _hasher;
    private readonly IUnitOfWork _unitOfWork;

    public LoginUserHandler(IUsersRepository usersRepository, ITokenIssuer tokenIssuer, IMapper mapper,
        IPasswordHasher<User> hasher, IUnitOfWork unitOfWork)
    {
        _usersRepository = usersRepository;
        _tokenIssuer = tokenIssuer;
        _mapper = mapper;
        _hasher = hasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _usersRepository.GetByEmailAsync(request.DataInfo.Login, cancellationToken);
        var password = request.DataInfo.Password;
        var result = user?.VerifyPassword(_hasher, password) ?? PasswordVerificationResult.Failed;
        if (user is null || result == PasswordVerificationResult.Failed)
            throw new ApplicationErrorException(ErrorKind.Unauthorized, ValidationErrorMessages.InvalidCredentials,
                "invalid_credentials");

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.SetPassword(_hasher, password);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (!user.IsEmailConfirmed)
            return new EmailConfirmationRequired(_tokenIssuer.CreateConfirmationToken(user), false);

        var token = _tokenIssuer.CreateAccessToken(user);

        var model = _mapper.Map<UserShortModel>(user);

        return new AuthResult(model, token);
    }
}
