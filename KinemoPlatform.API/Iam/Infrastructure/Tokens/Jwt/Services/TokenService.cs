using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Entities;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Iam.Infrastructure.Tokens.Jwt.Configuration;
using KinemoPlatform.API.Shared.Domain.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace KinemoPlatform.API.Iam.Infrastructure.Tokens.Jwt.Services;

public sealed class TokenService(
    TokenSettings settings, ITokenSessionRepository sessions, IUnitOfWork unitOfWork) : ITokenService
{
    public async Task<IssuedToken> IssueAsync(User user, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(settings.ExpirationMinutes);
        var id = Guid.NewGuid().ToString("N");
        await sessions.AddAsync(new TokenSession(id, user.Id, expires), cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
             new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
             new Claim(JwtRegisteredClaimNames.Jti, id),
             new Claim("role", user.Role)],
            notBefore: now, expires: expires,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)), SecurityAlgorithms.HmacSha256));
        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public async Task<bool> IsActiveAsync(string id, int userId, CancellationToken cancellationToken = default)
    {
        var session = await sessions.FindByIdAsync(id, cancellationToken);
        return session is not null && session.UserId == userId &&
               session.RevokedAt is null && session.ExpiresAt > DateTime.UtcNow;
    }

    public async Task RevokeAsync(string id, CancellationToken cancellationToken = default)
    {
        var session = await sessions.FindByIdAsync(id, cancellationToken);
        if (session is null) return;
        session.Revoke();
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}
