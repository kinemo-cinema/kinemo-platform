using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using KinemoPlatform.API.Ticketing.Domain.Model.Aggregates;
using KinemoPlatform.API.Ticketing.Domain.Model.Entities;
using KinemoPlatform.API.Ticketing.Domain.Model.ValueObjects;
using KinemoPlatform.API.Ticketing.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Ticketing.Infrastructure.Persistence.EFC.Repositories;

public class TicketingRepository(AppDbContext context) 
    : BaseRepository<TicketingIntegration>(context), ITicketingRepository
{
    public async Task<IEnumerable<TicketingIntegration>> ListWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TicketingIntegration>().AsNoTracking()
            .Include(item => item.SyncLogs)
            .Include(item => item.Occupancies)
            .AsSplitQuery().ToListAsync(cancellationToken);
    }

    public async Task<TicketingIntegration?> FindByIdWithDetailsAsync(int integrationId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TicketingIntegration>()
            .Include(t => t.SyncLogs)
            .Include(t => t.Occupancies)
            .FirstOrDefaultAsync(t => t.Id == integrationId, cancellationToken);
    }

    public async Task<ShowOccupancy?> FindOccupancyByShowIdAsync(int showId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<ShowOccupancy>()
            .FirstOrDefaultAsync(o => o.ShowId == showId, cancellationToken);
    }
    
    public async Task<IEnumerable<TicketingIntegration>> FindByFilterWithDetailsAsync(
        int? cinemaId, CancellationToken cancellationToken = default)
    {
        IQueryable<TicketingIntegration> query = Context.Set<TicketingIntegration>().AsNoTracking()
            .Include(item => item.SyncLogs)
            .Include(item => item.Occupancies)
            .AsSplitQuery();
        if (cinemaId is not null) query = query.Where(item => item.CinemaId == cinemaId.Value);
        return await query.OrderBy(item => item.Id).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByIdAsync(int integrationId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TicketingIntegration>().AnyAsync(t => t.Id == integrationId, cancellationToken);
    }

    public async Task<IEnumerable<SyncLog>> FindSyncLogsAsync(
        int integrationId, int? showId, ESyncStatus? status, CancellationToken cancellationToken = default)
    {
        IQueryable<SyncLog> query = Context.Set<SyncLog>().AsNoTracking().Where(s => s.IntegrationId == integrationId);
        if (showId is not null) query = query.Where(s => s.ShowId == showId.Value);
        if (status is not null) query = query.Where(s => s.Status == status.Value);
        return await query.OrderByDescending(s => s.ExecutedAt).ToListAsync(cancellationToken);
    }

    public async Task<SyncLog?> FindSyncLogByIdAsync(int integrationId, int syncId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<SyncLog>().AsNoTracking()
            .FirstOrDefaultAsync(s => s.IntegrationId == integrationId && s.Id == syncId, cancellationToken);
    }
}