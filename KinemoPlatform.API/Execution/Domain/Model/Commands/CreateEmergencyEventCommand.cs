namespace KinemoPlatform.API.Execution.Domain.Model.Commands;

public record CreateEmergencyEventCommand(int ExecutionId, string Reason);