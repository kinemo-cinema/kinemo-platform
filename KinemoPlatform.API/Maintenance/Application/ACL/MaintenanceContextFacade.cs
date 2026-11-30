using KinemoPlatform.API.Maintenance.Application.Services;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;
using KinemoPlatform.API.Maintenance.Interfaces.ACL;

namespace KinemoPlatform.API.Maintenance.Application.ACL;

public class MaintenanceContextFacade(IEquipmentQueryService equipmentQueryService) : IMaintenanceContextFacade
{
    public async Task<bool> HasOpenCriticalIncident(int roomId, CancellationToken cancellationToken = default)
    {
        return await equipmentQueryService.Handle(new HasOpenCriticalIncidentInRoomQuery(roomId), cancellationToken);
    }
}