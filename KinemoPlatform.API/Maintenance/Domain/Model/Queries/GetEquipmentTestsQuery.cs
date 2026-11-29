// GetEquipmentTestsQuery.cs
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Maintenance.Domain.Model.Queries;

public record GetEquipmentTestsQuery(int? EquipmentId = null, ETestResult? Result = null);