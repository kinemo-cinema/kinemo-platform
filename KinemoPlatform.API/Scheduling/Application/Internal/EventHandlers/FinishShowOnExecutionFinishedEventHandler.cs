using KinemoPlatform.API.Execution.Domain.Model.Events;
using KinemoPlatform.API.Scheduling.Application.Errors;
using KinemoPlatform.API.Scheduling.Application.Services;
using KinemoPlatform.API.Scheduling.Domain.Model.Aggregates;
using KinemoPlatform.API.Scheduling.Domain.Model.Commands;
using KinemoPlatform.API.Shared.Application.Internal.EventHandlers;
using KinemoPlatform.API.Shared.Application.Patterns;

namespace KinemoPlatform.API.Scheduling.Application.Internal.EventHandlers;

public class FinishShowOnExecutionFinishedEventHandler(
    IShowCommandService commandService,
    ILogger<FinishShowOnExecutionFinishedEventHandler> logger) : IEventHandler<ExecutionFinishedEvent>
{
    public async Task Handle(ExecutionFinishedEvent domainEvent, CancellationToken cancellationToken)
    {
        // The execution is already finished and saved. Never rethrow: that would fail a successful request.
        try
        {
            var result = await commandService.Handle(new FinishShowCommand(domainEvent.ShowId), cancellationToken);
            if (result is Result<Show, EShowError>.Failure failure)
                logger.LogWarning("Show {ShowId} was not marked as finished: {Error}", domainEvent.ShowId, failure.Error);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Finishing show {ShowId} failed", domainEvent.ShowId);
        }
    }
}