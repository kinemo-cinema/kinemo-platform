using Cortex.Mediator;
using KinemoPlatform.API.Execution.Application.Errors;
using KinemoPlatform.API.Execution.Application.Services;
using KinemoPlatform.API.Execution.Domain.Model.Aggregates;
using KinemoPlatform.API.Execution.Domain.Model.Commands;
using KinemoPlatform.API.Execution.Domain.Model.Entities;
using KinemoPlatform.API.Execution.Domain.Model.Events;
using KinemoPlatform.API.Execution.Domain.Model.ValueObjects;
using KinemoPlatform.API.Execution.Domain.Repositories;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Execution.Application.Internal.CommandServices;

public class ShowExecutionCommandService(
    IExecutionRepository executionRepository,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher) : IShowExecutionCommandService
{
    public async Task<Result<ShowExecution, EExecutionError>> Handle(StartExecutionCommand command,
        CancellationToken cancellationToken = default)
    {
        // Existence check only — no need to load the whole object graph.
        if (await executionRepository.ExistsActiveByShowIdAsync(command.ShowId, cancellationToken))
            return Fail<ShowExecution>(EExecutionError.ActiveExecutionExists);

        var execution = new ShowExecution(command);
        await executionRepository.AddAsync(execution, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new ExecutionStartedEvent(execution.Id, execution.ShowId), cancellationToken);

        return Ok(execution);
    }

    public async Task<Result<ShowExecution, EExecutionError>> Handle(PauseExecutionCommand command,
        CancellationToken cancellationToken = default)
    {
        var execution = await executionRepository.FindByIdWithDetailsAsync(command.ExecutionId, cancellationToken);
        if (execution is null) return Fail<ShowExecution>(EExecutionError.ExecutionNotFound);
        if (!execution.CanPause()) return Fail<ShowExecution>(EExecutionError.InvalidExecutionState);

        execution.Pause();
        executionRepository.Update(execution);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Ok(execution);
    }

    public async Task<Result<ShowExecution, EExecutionError>> Handle(ResumeExecutionCommand command,
        CancellationToken cancellationToken = default)
    {
        var execution = await executionRepository.FindByIdWithDetailsAsync(command.ExecutionId, cancellationToken);
        if (execution is null) return Fail<ShowExecution>(EExecutionError.ExecutionNotFound);
        if (!execution.CanResume()) return Fail<ShowExecution>(EExecutionError.InvalidExecutionState);

        execution.Resume();
        executionRepository.Update(execution);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Ok(execution);
    }

    public async Task<Result<ShowExecution, EExecutionError>> Handle(FinishExecutionCommand command,
        CancellationToken cancellationToken = default)
    {
        var execution = await executionRepository.FindByIdWithDetailsAsync(command.ExecutionId, cancellationToken);
        if (execution is null) return Fail<ShowExecution>(EExecutionError.ExecutionNotFound);
        if (!execution.CanFinish()) return Fail<ShowExecution>(EExecutionError.InvalidExecutionState);

        execution.Finish();
        executionRepository.Update(execution);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new ExecutionFinishedEvent(execution.Id), cancellationToken);

        return Ok(execution);
    }

    /// <summary>Translates a target status into the matching transition. Emergency stops are not a status change:
    /// they need a reason and create an emergency event.</summary>
    public Task<Result<ShowExecution, EExecutionError>> Handle(ChangeExecutionStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        return command.TargetStatus switch
        {
            EExecutionStatus.Paused => Handle(new PauseExecutionCommand(command.ExecutionId), cancellationToken),
            EExecutionStatus.InProgress => Handle(new ResumeExecutionCommand(command.ExecutionId), cancellationToken),
            EExecutionStatus.Finished => Handle(new FinishExecutionCommand(command.ExecutionId), cancellationToken),
            _ => Task.FromResult(Fail<ShowExecution>(EExecutionError.UnsupportedStatusChange))
        };
    }

    // ---- Emergency stop: the legacy route and the emergency-events collection share one core ----

    public async Task<Result<ShowExecution, EExecutionError>> Handle(TriggerEmergencyStopCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, execution, _) = await StopAsync(command.ExecutionId, command.Reason, cancellationToken);
        return error is { } failure ? Fail<ShowExecution>(failure) : Ok(execution!);
    }

    public async Task<Result<EmergencyEvent, EExecutionError>> Handle(CreateEmergencyEventCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, _, emergency) = await StopAsync(command.ExecutionId, command.Reason, cancellationToken);
        return error is { } failure ? Fail<EmergencyEvent>(failure) : Ok(emergency!);
    }

    private async Task<(EExecutionError? Error, ShowExecution? Execution, EmergencyEvent? Emergency)> StopAsync(
        int executionId, string reason, CancellationToken cancellationToken)
    {
        var execution = await executionRepository.FindByIdWithDetailsAsync(executionId, cancellationToken);
        if (execution is null) return (EExecutionError.ExecutionNotFound, null, null);
        if (!execution.CanTriggerEmergencyStop()) return (EExecutionError.InvalidExecutionState, null, null);

        var emergency = execution.TriggerEmergencyStop(reason);
        executionRepository.Update(execution);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new EmergencyStopTriggeredEvent(execution.Id, reason), cancellationToken);

        return (null, execution, emergency);
    }

    private static Result<T, EExecutionError> Ok<T>(T value) =>
        new Result<T, EExecutionError>.Success(value);

    private static Result<T, EExecutionError> Fail<T>(EExecutionError error) =>
        new Result<T, EExecutionError>.Failure(error);
}