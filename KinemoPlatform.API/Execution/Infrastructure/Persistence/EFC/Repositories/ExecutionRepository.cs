using KinemoPlatform.API.Execution.Domain.Model.Aggregates;
using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;
using KinemoPlatform.API.Execution.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Execution.Infrastructure.Persistence.EFC.Repositories;

public class ExecutionRepository(AppDbContext context)
    : BaseRepository<ShowExecution>(context), IExecutionRepository
{
    public async Task<IEnumerable<ShowExecution>> ListWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<ShowExecution>().AsNoTracking()
            .Include(item => item.Sequences)
            .Include(item => item.SyncEvents)
            .Include(item => item.HardwareLogs)
            .Include(item => item.EmergencyEvents)
            .AsSplitQuery().ToListAsync(cancellationToken);
    }

    public async Task<ShowExecution?> FindByIdWithDetailsAsync(int executionId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<ShowExecution>()
            .Include(e => e.Sequences)
            .Include(e => e.SyncEvents)
            .Include(e => e.HardwareLogs)
            .Include(e => e.EmergencyEvents)
            .FirstOrDefaultAsync(e => e.Id == executionId, cancellationToken);
    }

    public async Task<ShowExecution?> FindActiveByShowIdAsync(int showId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<ShowExecution>()
            .Include(e => e.Sequences)
            .Include(e => e.SyncEvents)
            .Include(e => e.HardwareLogs)
            .Include(e => e.EmergencyEvents)
            .FirstOrDefaultAsync(e => e.ShowId == showId &&
                                      (e.Status == EExecutionStatus.InProgress || e.Status == EExecutionStatus.Paused),
                cancellationToken);
    }

    public async Task<bool> ExistsActiveByShowIdAsync(int showId, CancellationToken cancellationToken = default) =>
        await Context.Set<ShowExecution>().AnyAsync(e => e.ShowId == showId &&
                                                         (e.Status == EExecutionStatus.InProgress || e.Status == EExecutionStatus.Paused), cancellationToken); 
    
    public async Task<IEnumerable<ShowExecution>> FindByFilterAsync(
        int? showId, EExecutionStatus? status, bool? active, CancellationToken cancellationToken = default)
    {
        IQueryable<ShowExecution> query = Context.Set<ShowExecution>().AsNoTracking()
            .Include(e => e.Sequences)
            .Include(e => e.SyncEvents)
            .Include(e => e.HardwareLogs)
            .Include(e => e.EmergencyEvents)
            .AsSplitQuery();

        if (showId is not null) query = query.Where(e => e.ShowId == showId.Value);
        if (status is not null) query = query.Where(e => e.Status == status.Value);
        if (active is true)
            query = query.Where(e => e.Status == EExecutionStatus.InProgress || e.Status == EExecutionStatus.Paused);
        if (active is false)
            query = query.Where(e => e.Status == EExecutionStatus.Finished || e.Status == EExecutionStatus.EmergencyStopped);

        return await query.OrderBy(e => e.Id).ToListAsync(cancellationToken);
    }
}