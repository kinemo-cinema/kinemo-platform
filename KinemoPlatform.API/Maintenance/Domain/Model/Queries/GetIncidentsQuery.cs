// GetIncidentsQuery.cs
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Domain.Model.Queries;

/// <summary>Filtered list of incidents. Every filter is optional and filters combine with AND.</summary>
public record GetIncidentsQuery(int? EquipmentId = null, EIncidentSeverity? Severity = null, EIncidentStatus? Status = null);