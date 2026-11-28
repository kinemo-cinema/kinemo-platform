using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Domain.Model.Queries;

/// <summary>Filtered list of maintenance orders. Every filter is optional and filters combine with AND.</summary>
public record GetMaintenanceOrdersQuery(int? EquipmentId = null, EMaintenanceStatus? Status = null);