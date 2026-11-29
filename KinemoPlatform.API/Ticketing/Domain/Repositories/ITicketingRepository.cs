using KinemoPlatform.API.Ticketing.Domain.Model.Aggregates;
using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Ticketing.Domain.Model.Entities;
using KinemoPlatform.API.Ticketing.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Ticketing.Domain.Repositories;

/// <summary>
///     Represents the ticketing integration repository.
/// </summary>
public interface ITicketingRepository : IBaseRepository<TicketingIntegration>
{
    Task<IEnumerable<TicketingIntegration>> ListWithDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves an integration by its ID, eagerly loading sync logs and occupancies.
    /// </summary>
    Task<TicketingIntegration?> FindByIdWithDetailsAsync(int integrationId, CancellationToken cancellationToken = default);


    /// <summary>
    ///     Retrieves the occupancy record for a specific show.
    /// </summary>
    Task<ShowOccupancy?> FindOccupancyByShowIdAsync(int showId, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TicketingIntegration>> FindByFilterWithDetailsAsync(int? cinemaId,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(int integrationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<SyncLog>> FindSyncLogsAsync(int integrationId, int? showId, ESyncStatus? status,
        CancellationToken cancellationToken = default);
    Task<SyncLog?> FindSyncLogByIdAsync(int integrationId, int syncId, CancellationToken cancellationToken = default);
}