using Cortex.Mediator;
using KinemoPlatform.API.Maintenance.Application.Errors;
using KinemoPlatform.API.Maintenance.Application.Services;
using KinemoPlatform.API.Maintenance.Domain.Model.Aggregates;
using KinemoPlatform.API.Maintenance.Domain.Model.Commands;
using KinemoPlatform.API.Maintenance.Domain.Model.Entities;
using KinemoPlatform.API.Maintenance.Domain.Model.Events;
using KinemoPlatform.API.Maintenance.Domain.Model.ValueObjects;
using KinemoPlatform.API.Maintenance.Domain.Repositories;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;

namespace KinemoPlatform.API.Maintenance.Application.Internal.CommandServices;

public class EquipmentCommandService(
    IEquipmentRepository equipmentRepository,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher) : IEquipmentCommandService
{
    public async Task<Result<Equipment, EEquipmentError>> Handle(RegisterEquipmentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (await equipmentRepository.ExistsByNameAndRoomAsync(command.Name, command.RoomId, cancellationToken))
            return Fail<Equipment>(EEquipmentError.DuplicateEquipment);

        var equipment = new Equipment(command);
        await equipmentRepository.AddAsync(equipment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new EquipmentRegisteredEvent(equipment.Id, equipment.RoomId, equipment.EquipmentType),
            cancellationToken);

        return Ok(equipment);
    }

    // ---- Legacy handlers (deprecated routes): same behavior, built on the shared cores below ----

    public async Task<Result<Equipment, EEquipmentError>> Handle(RegisterIncidentCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, equipment, _) = await ReportIncidentAsync(
            command.EquipmentId, command.Description, command.Severity, cancellationToken);
        return error is { } failure ? Fail<Equipment>(failure) : Ok(equipment!);
    }

    public async Task<Result<Equipment, EEquipmentError>> Handle(RunEquipmentTestCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, equipment, _) = await RunTestAsync(command.EquipmentId, command.Channel, cancellationToken);
        return error is { } failure ? Fail<Equipment>(failure) : Ok(equipment!);
    }

    // ---- Handlers for the top-level collections ----

    public async Task<Result<Incident, EEquipmentError>> Handle(CreateIncidentCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, _, incident) = await ReportIncidentAsync(
            command.EquipmentId, command.Description, command.Severity, cancellationToken);
        return error is { } failure ? Fail<Incident>(failure) : Ok(incident!);
    }

    public async Task<Result<EquipmentTest, EEquipmentError>> Handle(CreateEquipmentTestCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, _, test) = await RunTestAsync(command.EquipmentId, command.Channel, cancellationToken);
        return error is { } failure ? Fail<EquipmentTest>(failure) : Ok(test!);
    }

    // ---- Shared cores ----

    private async Task<(EEquipmentError? Error, Equipment? Equipment, Incident? Incident)> ReportIncidentAsync(
        int equipmentId, string description, EIncidentSeverity severity, CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdWithDetailsAsync(equipmentId, cancellationToken);
        if (equipment is null) return (EEquipmentError.EquipmentNotFound, null, null);

        var incident = equipment.ReportIncident(description, severity);
        equipmentRepository.Update(equipment);
        await unitOfWork.CompleteAsync(cancellationToken);

        // The incident has its database id once the changes are saved.
        await domainEventPublisher.PublishAsync(
            new IncidentReportedEvent(equipment.Id, incident.Id, incident.Severity), cancellationToken);
        return (null, equipment, incident);
    }

    private async Task<(EEquipmentError? Error, Equipment? Equipment, EquipmentTest? Test)> RunTestAsync(
        int equipmentId, EEffectChannel channel, CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdWithDetailsAsync(equipmentId, cancellationToken);
        if (equipment is null) return (EEquipmentError.EquipmentNotFound, null, null);

        var test = equipment.RunTest(channel);
        equipmentRepository.Update(equipment);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new EquipmentTestedEvent(equipment.Id, test.Id, channel, test.Result == ETestResult.Passed),
            cancellationToken);
        return (null, equipment, test);
    }

    private static Result<T, EEquipmentError> Ok<T>(T value) =>
        new Result<T, EEquipmentError>.Success(value);

    private static Result<T, EEquipmentError> Fail<T>(EEquipmentError error) =>
        new Result<T, EEquipmentError>.Failure(error);
}