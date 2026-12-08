using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RemoteAccess.Common.Extensions;
using RemoteAccess.Common.Security;
using RemoteAccess.Common.Errors;
using RemoteAccess.Domain.Models.Users;
using RemoteAccess.Domain.Services.Token;

namespace RemoteAccess.Infrastructure.Services;

public sealed class JwtTokenIssuer(IOptions<JwtOptions> options) : ITokenIssuer
{
    private readonly JwtOptions _options = options.Value;

    public Token CreateAccessToken(User user)
    {
        if (!user.IsEmailConfirmed)
            throw new ApplicationErrorException(ErrorKind.Forbidden, Domain.Models.Ecxeptions.ValidationErrorMessages.EmailUnconfirmed,
                "email_unconfirmed");
        return Issue(user, _options.Audience, _options.LifeTime, new Claim(EmailAuthentication.VerifiedClaim, "true"));
    }

    public Token CreateConfirmationToken(User user) =>
        Issue(user, EmailAuthentication.ConfirmationAudience(_options.Audience), TimeSpan.FromMinutes(30),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

    private Token Issue(User user, string audience, TimeSpan lifetime, Claim purpose)
    {
        var email = user.UserEmail.Email;
        var identity = new ClaimsIdentity([
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(ClaimsPrincipalExtensions.UserIdClaimType, user.Id.ToString()),
            purpose
        ]);
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.CreateJwtSecurityToken(_options.Issuer, audience, identity,
            expires: DateTime.UtcNow.Add(lifetime),
            signingCredentials: new SigningCredentials(_options.GetSecurityKey(), SecurityAlgorithms.HmacSha512Signature));
        return new Token(handler.WriteToken(jwt), jwt.ValidTo);
    }
}
