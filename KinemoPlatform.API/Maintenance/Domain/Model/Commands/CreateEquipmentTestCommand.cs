// CreateEquipmentTestCommand.cs
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Domain.Model.Commands;

public record CreateEquipmentTestCommand(int EquipmentId, EEffectChannel Channel);