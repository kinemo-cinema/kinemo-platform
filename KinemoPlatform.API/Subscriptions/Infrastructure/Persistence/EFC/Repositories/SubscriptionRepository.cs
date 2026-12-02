using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Domain.Model.ValueObjects;
using KinemoPlatform.API.Subscriptions.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

public class SubscriptionRepository(AppDbContext context)
    : BaseRepository<Subscription>(context), ISubscriptionRepository
{
    public Task<bool> ExistsActiveByCinemaIdAsync(
        int cinemaId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        return Context.Set<Subscription>().AnyAsync(
            s => s.CinemaId == cinemaId &&
                 s.Status == ESubscriptionStatus.Active &&
                 s.EndDate > now,
            cancellationToken);
    }

    public async Task<IEnumerable<Subscription>> ListWithDetailsAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .AsNoTracking()
            .Include(s => s.Cinema)
            .Include(s => s.Transactions)
            .Include(s => s.Upgrades)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task<Subscription?> FindByIdWithDetailsAsync(
        int subscriptionId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .Include(s => s.Cinema)
            .Include(s => s.Transactions)
            .Include(s => s.Upgrades)
            .AsSplitQuery()
            .FirstOrDefaultAsync(
                s => s.Id == subscriptionId,
                cancellationToken);
    }

    public async Task<Subscription?> FindByCinemaIdAsync(
        int cinemaId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .Include(s => s.Cinema)
            .Include(s => s.Transactions)
            .Include(s => s.Upgrades)
            .AsSplitQuery()
            .Where(s => s.CinemaId == cinemaId)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Subscription>> FindByFilterWithDetailsAsync(
        int? cinemaId,
        ESubscriptionStatus? status,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Subscription> query = Context.Set<Subscription>()
            .AsNoTracking()
            .Include(s => s.Cinema)
            .Include(s => s.Transactions)
            .Include(s => s.Upgrades)
            .AsSplitQuery();

        if (cinemaId is not null)
            query = query.Where(s => s.CinemaId == cinemaId.Value);

        if (status is not null)
            query = query.Where(s => s.Status == status.Value);

        query = cinemaId is not null
            ? query.OrderByDescending(s => s.EndDate)
            : query.OrderBy(s => s.Id);

        return await query.ToListAsync(cancellationToken);
    }
}