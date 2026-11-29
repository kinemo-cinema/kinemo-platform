using KinemoPlatform.API.Iam.Domain.Model.Entities;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace KinemoPlatform.API.Iam.Infrastructure.Persistence.EFC.Repositories;

public sealed class TokenSessionRepository(AppDbContext context) : ITokenSessionRepository
{
    public async Task AddAsync(TokenSession session, CancellationToken cancellationToken = default) =>
        await context.Set<TokenSession>().AddAsync(session, cancellationToken);

    public async Task<TokenSession?> FindByIdAsync(string id, CancellationToken cancellationToken = default) =>
        await context.Set<TokenSession>().FindAsync([id], cancellationToken);
}
