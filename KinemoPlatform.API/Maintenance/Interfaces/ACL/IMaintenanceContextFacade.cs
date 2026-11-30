namespace KinemoPlatform.API.Maintenance.Interfaces.ACL;

/// <summary>Facade that exposes Maintenance data to other bounded contexts.</summary>
public interface IMaintenanceContextFacade
{
    /// <summary>True when some equipment of the room has a critical incident that is not resolved yet.</summary>
    Task<bool> HasOpenCriticalIncident(int roomId, CancellationToken cancellationToken = default);
}