using MediatR;
using Microsoft.AspNetCore.Identity;
using RemoteAccess.Common.Data;
using RemoteAccess.Domain.Models.Ecxeptions;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Application.Features.Users.Models;
using RemoteAccess.Data.DataProviders.Users.Model;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Token;
using AutoMapper;

namespace RemoteAccess.Application.Features.Users.Commands;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, AuthResult>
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

    public async Task<AuthResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _usersRepository.GetByEmailAsync(request.DataInfo.Login, cancellationToken);
        var password = request.DataInfo.Password;
        var result = user?.VerifyPassword(_hasher, password) ?? PasswordVerificationResult.Failed;
        if (user is null || result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException(ValidationErrorMessages.InvalidCredentials);

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.SetPassword(_hasher, password);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var token = await _tokenIssuer.CreateToken(user.Id, user.UserEmail.Email);

        var model = _mapper.Map<UserShortModel>(user);

        return new AuthResult(model, token);
    }
}
