using KinemoPlatform.API.Iam.Domain.Model.Aggregates;

namespace KinemoPlatform.API.Iam.Application.Internal.OutboundServices;

public sealed record IssuedToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    Task<IssuedToken> IssueAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> IsActiveAsync(string id, int userId, CancellationToken cancellationToken = default);
    Task RevokeAsync(string id, CancellationToken cancellationToken = default);
}
