using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Execution.Domain.Model.Commands;

public record ChangeExecutionStatusCommand(int ExecutionId, EExecutionStatus TargetStatus);