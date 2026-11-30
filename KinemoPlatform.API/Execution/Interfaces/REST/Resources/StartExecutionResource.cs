using System.ComponentModel.DataAnnotations;

namespace KinemoPlatform.API.Execution.Interfaces.REST.Resources;

/// <param name="SensoryContentId">Deprecated and ignored: the effects come from the show's movie.</param>
public record StartExecutionResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidExecutionShowId")] int ShowId,
    int SensoryContentId = 0);