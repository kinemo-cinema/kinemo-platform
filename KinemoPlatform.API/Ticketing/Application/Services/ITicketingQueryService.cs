using KinemoPlatform.API.Ticketing.Domain.Model.Aggregates;
using KinemoPlatform.API.Ticketing.Domain.Model.Entities;
using KinemoPlatform.API.Ticketing.Domain.Model.Queries;

namespace KinemoPlatform.API.Ticketing.Application.Services;

public interface ITicketingQueryService
{
    Task<IEnumerable<TicketingIntegration>> Handle(GetAllIntegrationsQuery query, CancellationToken cancellationToken = default);

    Task<TicketingIntegration?> Handle(GetIntegrationByIdQuery query, CancellationToken cancellationToken = default);
    
    Task<ShowOccupancy?> Handle(GetOccupancyByShowIdQuery query, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TicketingIntegration>> Handle(GetIntegrationsQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<SyncLog>?> Handle(GetSyncLogsQuery query, CancellationToken cancellationToken = default);
    Task<SyncLog?> Handle(GetSyncLogByIdQuery query, CancellationToken cancellationToken = default);
}