using KinemoPlatform.API.Ticketing.Application.Services;
using KinemoPlatform.API.Ticketing.Domain.Model.Aggregates;
using KinemoPlatform.API.Ticketing.Domain.Model.Entities;
using KinemoPlatform.API.Ticketing.Domain.Model.Queries;
using KinemoPlatform.API.Ticketing.Domain.Repositories;

namespace KinemoPlatform.API.Ticketing.Application.Internal.QueryServices;

public class TicketingQueryService(ITicketingRepository ticketingRepository) : ITicketingQueryService
{
    public Task<IEnumerable<TicketingIntegration>> Handle(GetAllIntegrationsQuery query, CancellationToken cancellationToken = default) =>
        ticketingRepository.ListWithDetailsAsync(cancellationToken);

    public async Task<TicketingIntegration?> Handle(GetIntegrationByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await ticketingRepository.FindByIdWithDetailsAsync(query.IntegrationId, cancellationToken);
    }

    public async Task<ShowOccupancy?> Handle(GetOccupancyByShowIdQuery query, CancellationToken cancellationToken = default)
    {
        return await ticketingRepository.FindOccupancyByShowIdAsync(query.ShowId, cancellationToken);
    }
    
    public async Task<IEnumerable<TicketingIntegration>> Handle(GetIntegrationsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await ticketingRepository.FindByFilterWithDetailsAsync(query.CinemaId, cancellationToken);
    }

    /// <summary>Null when the integration does not exist.</summary>
    public async Task<IEnumerable<SyncLog>?> Handle(GetSyncLogsQuery query, CancellationToken cancellationToken = default)
    {
        if (!await ticketingRepository.ExistsByIdAsync(query.IntegrationId, cancellationToken)) return null;
        return await ticketingRepository.FindSyncLogsAsync(query.IntegrationId, query.ShowId, query.Status, cancellationToken);
    }

    public async Task<SyncLog?> Handle(GetSyncLogByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await ticketingRepository.FindSyncLogByIdAsync(query.IntegrationId, query.SyncId, cancellationToken);
    }
}