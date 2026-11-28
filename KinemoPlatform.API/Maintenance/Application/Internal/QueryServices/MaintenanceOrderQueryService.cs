using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Repositories;
using KinemoPlatform.API.Maintenance.Application.Services;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;

namespace KinemoPlatform.API.Maintenance.Application.Internal.QueryServices;

public class MaintenanceOrderQueryService(IMaintenanceOrderRepository maintenanceOrderRepository) : IMaintenanceOrderQueryService
{
    public async Task<IEnumerable<MaintenanceOrder>> HandleGetByEquipmentId(int equipmentId, CancellationToken cancellationToken = default)
    {
        return await maintenanceOrderRepository.FindByEquipmentIdAsync(equipmentId, cancellationToken);
    }
    public async Task<IEnumerable<MaintenanceOrder>> Handle(GetMaintenanceOrdersQuery query,
        CancellationToken cancellationToken = default)
    {
        return await maintenanceOrderRepository.FindByFilterAsync(query.EquipmentId, query.Status, cancellationToken);
    }

    public async Task<MaintenanceOrder?> Handle(GetMaintenanceOrderByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await maintenanceOrderRepository.FindByIdAsync(query.OrderId, cancellationToken);
    }
    
}