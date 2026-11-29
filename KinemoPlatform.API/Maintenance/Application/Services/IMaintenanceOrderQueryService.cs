using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;

namespace KinemoPlatform.API.Maintenance.Application.Services;

public interface IMaintenanceOrderQueryService
{
    Task<IEnumerable<MaintenanceOrder>> HandleGetByEquipmentId(int equipmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<MaintenanceOrder>> Handle(GetMaintenanceOrdersQuery query, CancellationToken cancellationToken = default);
    Task<MaintenanceOrder?> Handle(GetMaintenanceOrderByIdQuery query, CancellationToken cancellationToken = default);
}