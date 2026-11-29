using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;
using KinemoPlatform.API.Maintenance.Domain.Repositories;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Maintenance.Infrastructure.Persistence.EFC.Repositories;

public class MaintenanceOrderRepository(AppDbContext context) 
    : BaseRepository<MaintenanceOrder>(context), IMaintenanceOrderRepository
{
    public async Task<IEnumerable<MaintenanceOrder>> FindByEquipmentIdAsync(int equipmentId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<MaintenanceOrder>()
            .Where(m => m.EquipmentId == equipmentId)
            .OrderByDescending(m => m.ScheduledDate)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<IEnumerable<MaintenanceOrder>> FindByFilterAsync(
        int? equipmentId, EMaintenanceStatus? status, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<MaintenanceOrder>().AsNoTracking().AsQueryable();
        if (equipmentId is not null) query = query.Where(m => m.EquipmentId == equipmentId.Value);
        if (status is not null) query = query.Where(m => m.Status == status.Value);

        // Same ordering as FindByEquipmentIdAsync, so the legacy and the new route return the same sequence.
        return await query.OrderByDescending(m => m.ScheduledDate).ToListAsync(cancellationToken);
    }
}