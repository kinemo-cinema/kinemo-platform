// CreateEquipmentTestResource.cs
using System.ComponentModel.DataAnnotations;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Interfaces.REST.Resources;

public record CreateEquipmentTestResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidMaintenanceEquipmentId")]
    int EquipmentId,
    [EnumDataType(typeof(EEffectChannel), ErrorMessage = "InvalidEffectChannel")]
    EEffectChannel Channel);