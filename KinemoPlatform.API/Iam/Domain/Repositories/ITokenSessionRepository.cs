using KinemoPlatform.API.Iam.Domain.Model.Entities;

namespace KinemoPlatform.API.Iam.Domain.Repositories;

public interface ITokenSessionRepository
{
    Task AddAsync(TokenSession session, CancellationToken cancellationToken = default);
    Task<TokenSession?> FindByIdAsync(string id, CancellationToken cancellationToken = default);
}
