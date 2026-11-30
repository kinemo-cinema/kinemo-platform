using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Entities;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;

namespace KinemoPlatform.API.Maintenance.Application.Services;

public interface IEquipmentQueryService
{
    Task<Equipment?> Handle(GetEquipmentByIdQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<Equipment>> Handle(GetAllEquipmentQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<Incident>> Handle(GetIncidentsByEquipmentIdQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<Incident>> Handle(GetIncidentsQuery query, CancellationToken cancellationToken = default);
    Task<Incident?> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<EquipmentTest>> Handle(GetEquipmentTestsQuery query, CancellationToken cancellationToken = default);
    Task<EquipmentTest?> Handle(GetEquipmentTestByIdQuery query, CancellationToken cancellationToken = default);
    Task<bool> Handle(HasOpenCriticalIncidentInRoomQuery query, CancellationToken cancellationToken = default);
}