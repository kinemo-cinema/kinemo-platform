using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Entities;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Maintenance.Domain.Repositories;

/// <summary>
///     Represents the equipment repository in the Kinemo Platform.
/// </summary>
public interface IEquipmentRepository : IBaseRepository<Equipment>
{
    /// <summary>
    ///     Checks if an equipment with the given name already exists in a specific room.
    /// </summary>
    Task<bool> ExistsByNameAndRoomAsync(string name, int roomId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves equipment by ID, eagerly loading incidents and tests.
    /// </summary>
    Task<Equipment?> FindByIdWithDetailsAsync(int equipmentId, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<Incident>> FindIncidentsAsync(int? equipmentId, EIncidentSeverity? severity, EIncidentStatus? status,
        CancellationToken cancellationToken = default);
    Task<Incident?> FindIncidentByIdAsync(int incidentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EquipmentTest>> FindTestsAsync(int? equipmentId, ETestResult? result,
        CancellationToken cancellationToken = default);
    Task<EquipmentTest?> FindTestByIdAsync(int testId, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsOpenCriticalIncidentInRoomAsync(int roomId, CancellationToken cancellationToken = default);
}