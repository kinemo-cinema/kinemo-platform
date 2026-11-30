using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Entities;
using KinemoPlatform.API.Maintenance.Domain.Model.Queries;
using KinemoPlatform.API.Maintenance.Domain.Repositories;
using KinemoPlatform.API.Maintenance.Application.Services;

namespace KinemoPlatform.API.Maintenance.Application.Internal.QueryServices;

public class EquipmentQueryService(IEquipmentRepository equipmentRepository) : IEquipmentQueryService
{
    public async Task<Equipment?> Handle(GetEquipmentByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.FindByIdWithDetailsAsync(query.EquipmentId, cancellationToken);
    }

    public async Task<IEnumerable<Equipment>> Handle(GetAllEquipmentQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.ListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Incident>> Handle(GetIncidentsByEquipmentIdQuery query, CancellationToken cancellationToken = default)
    {
        var equipment = await equipmentRepository.FindByIdWithDetailsAsync(query.EquipmentId, cancellationToken);
        return equipment?.Incidents ?? new List<Incident>();
    }
    
    public async Task<IEnumerable<Incident>> Handle(GetIncidentsQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.FindIncidentsAsync(query.EquipmentId, query.Severity, query.Status, cancellationToken);
    }

    public async Task<Incident?> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.FindIncidentByIdAsync(query.IncidentId, cancellationToken);
    }

    public async Task<IEnumerable<EquipmentTest>> Handle(GetEquipmentTestsQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.FindTestsAsync(query.EquipmentId, query.Result, cancellationToken);
    }

    public async Task<EquipmentTest?> Handle(GetEquipmentTestByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.FindTestByIdAsync(query.TestId, cancellationToken);
    }
    
    public async Task<bool> Handle(HasOpenCriticalIncidentInRoomQuery query, CancellationToken cancellationToken = default)
    {
        return await equipmentRepository.ExistsOpenCriticalIncidentInRoomAsync(query.RoomId, cancellationToken);
    }
}