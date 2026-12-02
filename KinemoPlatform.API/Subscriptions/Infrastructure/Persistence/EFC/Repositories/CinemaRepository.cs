using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

public class CinemaRepository(AppDbContext context)
    : BaseRepository<Cinema>(context), ICinemaRepository
{
    public async Task<IEnumerable<Cinema>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Cinema>()
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }
}