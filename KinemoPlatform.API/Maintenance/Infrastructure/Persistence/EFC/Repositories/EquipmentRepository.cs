using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Entities;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;
using KinemoPlatform.API.Maintenance.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Maintenance.Infrastructure.Persistence.EFC.Repositories;

public class EquipmentRepository(AppDbContext context) 
    : BaseRepository<Equipment>(context), IEquipmentRepository
{
    public async Task<bool> ExistsByNameAndRoomAsync(string name, int roomId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Equipment>().AnyAsync(e => e.Name == name && e.RoomId == roomId, cancellationToken);
    }

    public async Task<Equipment?> FindByIdWithDetailsAsync(int equipmentId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Equipment>()
            .Include(e => e.Incidents)
            .Include(e => e.Tests)
            .ThenInclude(t => t.ChannelTests)
            .FirstOrDefaultAsync(e => e.Id == equipmentId, cancellationToken);
    }

    // Override to include incidents and tests when listing all equipment
    public override async Task<IEnumerable<Equipment>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<Equipment>()
            .Include(e => e.Incidents)
            .Include(e => e.Tests)
            .ThenInclude(t => t.ChannelTests)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<IEnumerable<Incident>> FindIncidentsAsync(
        int? equipmentId, EIncidentSeverity? severity, EIncidentStatus? status,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Incident> query = Context.Set<Incident>().AsNoTracking();
        if (equipmentId is not null) query = query.Where(i => i.EquipmentId == equipmentId.Value);
        if (severity is not null) query = query.Where(i => i.Severity == severity.Value);
        if (status is not null) query = query.Where(i => i.Status == status.Value);

        var incidents = await query.ToListAsync(cancellationToken);

        // Most urgent first, then newest. Ordered here, not in SQL, because the severity is stored as text
        // and would sort alphabetically.
        return incidents.OrderByDescending(i => i.Severity).ThenByDescending(i => i.ReportedAt).ToList();
    }

    public async Task<Incident?> FindIncidentByIdAsync(int incidentId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Incident>().AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == incidentId, cancellationToken);
    }

    public async Task<IEnumerable<EquipmentTest>> FindTestsAsync(
        int? equipmentId, ETestResult? result, CancellationToken cancellationToken = default)
    {
        IQueryable<EquipmentTest> query = Context.Set<EquipmentTest>().AsNoTracking().Include(t => t.ChannelTests);
        if (equipmentId is not null) query = query.Where(t => t.EquipmentId == equipmentId.Value);
        if (result is not null) query = query.Where(t => t.Result == result.Value);
        return await query.OrderByDescending(t => t.TestDate).ToListAsync(cancellationToken);
    }

    public async Task<EquipmentTest?> FindTestByIdAsync(int testId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<EquipmentTest>().AsNoTracking().Include(t => t.ChannelTests)
            .FirstOrDefaultAsync(t => t.Id == testId, cancellationToken);
    }
    
    public async Task<bool> ExistsOpenCriticalIncidentInRoomAsync(int roomId, CancellationToken cancellationToken = default)
    {
        var query = from incident in Context.Set<Incident>()
            join equipment in Context.Set<Equipment>() on incident.EquipmentId equals equipment.Id
            where equipment.RoomId == roomId
                  && incident.Severity == EIncidentSeverity.Critical
                  && (incident.Status == EIncidentStatus.Open || incident.Status == EIncidentStatus.InProgress)
            select incident.Id;
        return await query.AnyAsync(cancellationToken);
    }
}