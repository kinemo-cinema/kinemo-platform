using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Execution.Domain.Model.Queries;

/// <summary>Filtered list of executions. Every filter is optional and filters combine with AND.
/// Active means in progress or paused.</summary>
public record GetExecutionsQuery(int? ShowId = null, EExecutionStatus? Status = null, bool? Active = null);