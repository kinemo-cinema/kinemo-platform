// CreateIncidentResource.cs
using System.ComponentModel.DataAnnotations;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Interfaces.REST.Resources;

public record CreateIncidentResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidMaintenanceEquipmentId")]
    int EquipmentId,
    [Required(ErrorMessage = "RequiredIncidentDescription")]
    [StringLength(1000, ErrorMessage = "InvalidIncidentDescriptionLength")]
    string Description,
    [EnumDataType(typeof(EIncidentSeverity), ErrorMessage = "InvalidIncidentSeverity")]
    EIncidentSeverity Severity);