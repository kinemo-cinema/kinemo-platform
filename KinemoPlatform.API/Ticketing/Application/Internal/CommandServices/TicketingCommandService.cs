using Cortex.Mediator;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Ticketing.Application.Errors;
using KinemoPlatform.API.Ticketing.Application.Services;
using KinemoPlatform.API.Ticketing.Domain.ExternalServices;
using KinemoPlatform.API.Ticketing.Domain.Model.Aggregates;
using KinemoPlatform.API.Ticketing.Domain.Model.Commands;
using KinemoPlatform.API.Ticketing.Domain.Model.Entities;
using KinemoPlatform.API.Ticketing.Domain.Model.Events;
using KinemoPlatform.API.Ticketing.Domain.Repositories;

namespace KinemoPlatform.API.Ticketing.Application.Internal.CommandServices;

public class TicketingCommandService(
    ITicketingRepository ticketingRepository,
    IExternalTicketingClient externalClient,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher) : ITicketingCommandService
{
    // Matches the maximum length of the SyncLog.ErrorDetails column.
    private const int MaxErrorDetailsLength = 1000;
    private const string NoDataMessage = "External system returned no data.";

    public async Task<Result<TicketingIntegration, ETicketingError>> Handle(CreateIntegrationCommand command,
        CancellationToken cancellationToken = default)
    {
        var integration = new TicketingIntegration(command);
        await ticketingRepository.AddAsync(integration, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Ok(integration);
    }

    // Legacy handler (deprecated route): returns the integration.
    public async Task<Result<TicketingIntegration, ETicketingError>> Handle(SyncOccupancyCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, integration, _) = await SyncAsync(command.IntegrationId, command.ShowId, cancellationToken);
        return error is { } failure ? Fail<TicketingIntegration>(failure) : Ok(integration!);
    }

    // Handler for the syncs collection: returns the sync record (Success or Failed).
    public async Task<Result<SyncLog, ETicketingError>> Handle(CreateSyncCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, _, syncLog) = await SyncAsync(command.IntegrationId, command.ShowId, cancellationToken);
        return error is { } failure ? Fail<SyncLog>(failure) : Ok(syncLog!);
    }

    private async Task<(ETicketingError? Error, TicketingIntegration? Integration, SyncLog? SyncLog)> SyncAsync(
        int integrationId, int showId, CancellationToken cancellationToken)
    {
        var integration = await ticketingRepository.FindByIdWithDetailsAsync(integrationId, cancellationToken);
        if (integration is null) return (ETicketingError.IntegrationNotFound, null, null);

        // Only the call to the external provider decides whether the sync failed.
        var (externalData, failureReason) =
            await FetchOccupancyAsync(integration.ProviderName, showId, cancellationToken);

        if (externalData is null)
        {
            var reason = failureReason ?? NoDataMessage;
            var failedLog = integration.RegisterFailedSync(showId, reason);
            ticketingRepository.Update(integration);
            await unitOfWork.CompleteAsync(cancellationToken);

            await domainEventPublisher.PublishAsync(
                new SyncFailedEvent(integration.Id, showId, reason), cancellationToken);

            return (null, integration, failedLog);
        }

        var syncLog = integration.RegisterSuccessfulSync(showId, externalData.TotalSeats, externalData.OccupiedSeats);
        ticketingRepository.Update(integration);
        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new OccupancySynchronizedEvent(integration.Id, showId, externalData.OccupiedSeats),
            cancellationToken);

        return (null, integration, syncLog);
    }

    private async Task<(ExternalOccupancyData? Data, string? FailureReason)> FetchOccupancyAsync(
        string providerName, int showId, CancellationToken cancellationToken)
    {
        try
        {
            var data = await externalClient.GetOccupancyAsync(providerName, showId, cancellationToken);
            return data is null ? (null, NoDataMessage) : (data, null);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            return (null, Truncate(ex.Message));
        }
    }

    private static string Truncate(string text) =>
        text.Length <= MaxErrorDetailsLength ? text : text[..MaxErrorDetailsLength];

    private static Result<T, ETicketingError> Ok<T>(T value) =>
        new Result<T, ETicketingError>.Success(value);

    private static Result<T, ETicketingError> Fail<T>(ETicketingError error) =>
        new Result<T, ETicketingError>.Failure(error);
}