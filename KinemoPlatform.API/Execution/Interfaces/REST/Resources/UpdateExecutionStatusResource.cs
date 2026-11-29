using System.ComponentModel.DataAnnotations;
using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Execution.Interfaces.REST.Resources;

/// <summary>Target status: Paused (pause), InProgress (resume) or Finished (finish).
/// Emergency stops are created through the emergency-events collection.</summary>
public record UpdateExecutionStatusResource(
    [EnumDataType(typeof(EExecutionStatus), ErrorMessage = "InvalidExecutionStatus")]
    EExecutionStatus Status);