using Cortex.Mediator;
using KinemoPlatform.API.Shared.Application.Patterns;
using KinemoPlatform.API.Shared.Domain.Repositories;
using KinemoPlatform.API.Subscriptions.Application.Errors;
using KinemoPlatform.API.Subscriptions.Application.Services;
using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Domain.Model.Commands;
using KinemoPlatform.API.Subscriptions.Domain.Model.Entities;
using KinemoPlatform.API.Subscriptions.Domain.Model.Events;
using KinemoPlatform.API.Subscriptions.Domain.Repositories;

namespace KinemoPlatform.API.Subscriptions.Application.Internal.CommandServices;

public class SubscriptionCommandService(
    ISubscriptionRepository subscriptionRepository,
    ISubscriptionPlanRepository planRepository,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher,
    ICinemaRepository cinemaRepository) : ISubscriptionCommandService
{
    public async Task<Result<Subscription, ESubscriptionError>> Handle(
        CreateSubscriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        var cinema = await cinemaRepository.FindByIdAsync(
            command.CinemaId, cancellationToken);

        if (cinema is null)
            return Fail<Subscription>(ESubscriptionError.CinemaNotFound);

        var plan = await planRepository.FindByIdAsync(
            command.PlanId, cancellationToken);

        if (plan is null)
            return Fail<Subscription>(ESubscriptionError.PlanNotFound);

        if (await subscriptionRepository.ExistsActiveByCinemaIdAsync(
                command.CinemaId, cancellationToken))
            return Fail<Subscription>(
                ESubscriptionError.ActiveSubscriptionAlreadyExists);

        var subscription = new Subscription(command);

        await subscriptionRepository.AddAsync(
            subscription, cancellationToken);

        await unitOfWork.CompleteAsync(cancellationToken);

        await domainEventPublisher.PublishAsync(
            new SubscriptionCreatedEvent(
                subscription.Id,
                subscription.CinemaId,
                subscription.PlanId),
            cancellationToken);

        return Ok(subscription);
    }

    public async Task<Result<PaymentTransaction, ESubscriptionError>> Handle(
        ProcessPaymentCommand command,
        CancellationToken cancellationToken = default)
    {
        var subscription = await subscriptionRepository.FindByIdWithDetailsAsync(
            command.SubscriptionId, cancellationToken);
        if (subscription is null) return Fail<PaymentTransaction>(ESubscriptionError.SubscriptionNotFound);

        if (command.Amount <= 0 || string.IsNullOrWhiteSpace(command.PaymentToken))
            return Fail<PaymentTransaction>(ESubscriptionError.InvalidPayment);

        // There is no real payment gateway configured, so a payment is never simulated as approved.
        return Fail<PaymentTransaction>(ESubscriptionError.PaymentProviderUnavailable);
    }

    // Legacy handler (deprecated /upgrades route): returns the subscription.
    public async Task<Result<Subscription, ESubscriptionError>> Handle(
        ChangePlanCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, subscription, _) = await ChangePlanAsync(command.SubscriptionId, command.NewPlanId, cancellationToken);
        return error is { } failure ? Fail<Subscription>(failure) : Ok(subscription!);
    }

    // Handler for the plan-changes collection: returns the plan-change record.
    public async Task<Result<SubscriptionUpgrade, ESubscriptionError>> Handle(
        CreatePlanChangeCommand command,
        CancellationToken cancellationToken = default)
    {
        var (error, _, upgrade) = await ChangePlanAsync(command.SubscriptionId, command.NewPlanId, cancellationToken);
        return error is { } failure ? Fail<SubscriptionUpgrade>(failure) : Ok(upgrade!);
    }

    private async Task<(ESubscriptionError? Error, Subscription? Subscription, SubscriptionUpgrade? Upgrade)>
        ChangePlanAsync(int subscriptionId, int newPlanId, CancellationToken cancellationToken)
    {
        var subscription = await subscriptionRepository.FindByIdWithDetailsAsync(subscriptionId, cancellationToken);
        if (subscription is null) return (ESubscriptionError.SubscriptionNotFound, null, null);

        var newPlan = await planRepository.FindByIdAsync(newPlanId, cancellationToken);
        if (newPlan is null) return (ESubscriptionError.PlanNotFound, null, null);

        if (subscription.PlanId == newPlanId) return (ESubscriptionError.InvalidPlanChange, null, null);

        var upgrade = subscription.ChangePlan(newPlanId);
        subscriptionRepository.Update(subscription);
        await unitOfWork.CompleteAsync(cancellationToken);

        return (null, subscription, upgrade);
    }

    private static Result<T, ESubscriptionError> Ok<T>(T value) =>
        new Result<T, ESubscriptionError>.Success(value);

    private static Result<T, ESubscriptionError> Fail<T>(ESubscriptionError error) =>
        new Result<T, ESubscriptionError>.Failure(error);
}
