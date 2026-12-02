using KinemoPlatform.API.Resources;
using Microsoft.Extensions.Localization;
using System.Net.Mime;
using KinemoPlatform.API.Subscriptions.Application.Errors;
using KinemoPlatform.API.Subscriptions.Application.Services;
using KinemoPlatform.API.Subscriptions.Domain.Model.Commands;
using KinemoPlatform.API.Subscriptions.Domain.Model.Queries;
using KinemoPlatform.API.Subscriptions.Domain.Model.ValueObjects;
using KinemoPlatform.API.Subscriptions.Interfaces.REST.Resources;
using KinemoPlatform.API.Subscriptions.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KinemoPlatform.API.Subscriptions.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscription")]
[Authorize(Policy = "Manager")]
public class SubscriptionsController(
    ISubscriptionCommandService commandService,
    ISubscriptionQueryService queryService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get All Subscriptions")]
    [EndpointDescription("Lists subscriptions. Optional filters combine with AND: cinemaId, status. Filtering by cinema returns its subscriptions newest first, so the first one is the current subscription (US41).")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? cinemaId,
        [FromQuery] ESubscriptionStatus? status,
        CancellationToken cancellationToken)
    {
        var items = await queryService.Handle(
            new GetSubscriptionsQuery(cinemaId, status),
            cancellationToken);

        return Ok(items.Select(
            SubscriptionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpPost]
    [EndpointSummary("Create Subscription")]
    [EndpointDescription("Contract a new service plan for a cinema (US39).")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateSubscription(
        [FromBody] CreateSubscriptionResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            CreateSubscriptionCommandFromResourceAssembler.ToCommandFromResource(resource);

        var result = await commandService.Handle(
            command, cancellationToken);

        return result.Fold<IActionResult>(
            subscription =>
            {
                var subscriptionResource =
                    SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription);

                return CreatedAtAction(
                    nameof(GetSubscriptionById),
                    new { subscriptionId = subscription.Id },
                    subscriptionResource);
            },
            MapSubscriptionError);
    }

    [HttpGet("{subscriptionId:int}")]
    [EndpointSummary("Get Subscription by Id")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubscriptionById(
        [FromRoute] int subscriptionId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByIdQuery(subscriptionId),
            cancellationToken);

        if (subscription is null)
            return MapSubscriptionError(
                ESubscriptionError.SubscriptionNotFound);

        return Ok(
            SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription));
    }

    [HttpGet("cinema/{cinemaId:int}")]
    [EndpointSummary("Get Subscription by Cinema Id")]
    [EndpointDescription("Check the current subscription status for a cinema (US41).")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Obsolete("Use GET /api/v1/subscriptions?cinemaId=")]
    public async Task<IActionResult> GetSubscriptionByCinemaId(
        [FromRoute] int cinemaId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByCinemaIdQuery(cinemaId),
            cancellationToken);

        if (subscription is null)
            return NotFound();

        return Ok(
            SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription));
    }

    [HttpPost("{subscriptionId:int}/payments")]
    [EndpointSummary("Process Payment")]
    [EndpointDescription("Process a subscription payment (US40). Returns the created payment transaction. Without a configured payment gateway the API answers 503.")]
    [ProducesResponseType(typeof(PaymentTransactionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ProcessPayment(
        [FromRoute] int subscriptionId,
        [FromBody] ProcessPaymentResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            ProcessPaymentCommandFromResourceAssembler.ToCommandFromResource(
                resource, subscriptionId);

        var result = await commandService.Handle(
            command, cancellationToken);

        return result.Fold<IActionResult>(
            transaction => CreatedAtAction(
                nameof(GetPaymentById),
                new
                {
                    subscriptionId,
                    paymentId = transaction.Id
                },
                PaymentTransactionResourceFromEntityAssembler.ToResourceFromEntity(transaction)),
            MapSubscriptionError);
    }

    [HttpPost("{subscriptionId:int}/upgrades")]
    [EndpointSummary("Change Plan")]
    [EndpointDescription("Upgrade or downgrade a subscription (US42).")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [Obsolete("Use POST /api/v1/subscriptions/{subscriptionId}/plan-changes")]
    public async Task<IActionResult> ChangePlan(
        [FromRoute] int subscriptionId,
        [FromBody] ChangePlanResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            ChangePlanCommandFromResourceAssembler.ToCommandFromResource(
                resource, subscriptionId);

        var result = await commandService.Handle(
            command, cancellationToken);

        return result.Fold<IActionResult>(
            subscription => Ok(
                SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription)),
            MapSubscriptionError);
    }

    [HttpGet("{subscriptionId:int}/payments")]
    [EndpointSummary("Get Payments")]
    [EndpointDescription("Lists the payment transactions of a subscription, newest first.")]
    [ProducesResponseType(typeof(IEnumerable<PaymentTransactionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayments(
        [FromRoute] int subscriptionId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByIdQuery(subscriptionId),
            cancellationToken);

        if (subscription is null)
            return MapSubscriptionError(
                ESubscriptionError.SubscriptionNotFound);

        return Ok(subscription.Transactions
            .OrderByDescending(t => t.ProcessedAt)
            .Select(
                PaymentTransactionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{subscriptionId:int}/payments/{paymentId:int}")]
    [EndpointSummary("Get Payment by Id")]
    [ProducesResponseType(typeof(PaymentTransactionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentById(
        [FromRoute] int subscriptionId,
        [FromRoute] int paymentId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByIdQuery(subscriptionId),
            cancellationToken);

        if (subscription is null)
            return MapSubscriptionError(
                ESubscriptionError.SubscriptionNotFound);

        var payment = subscription.Transactions
            .FirstOrDefault(t => t.Id == paymentId);

        if (payment is null)
            return MapSubscriptionError(
                ESubscriptionError.PaymentNotFound);

        return Ok(
            PaymentTransactionResourceFromEntityAssembler.ToResourceFromEntity(payment));
    }

    [HttpPost("{subscriptionId:int}/plan-changes")]
    [EndpointSummary("Create Plan Change")]
    [EndpointDescription("Moves the subscription to another plan, upgrading or downgrading (US42). Returns the plan change record.")]
    [ProducesResponseType(typeof(SubscriptionUpgradeResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePlanChange(
        [FromRoute] int subscriptionId,
        [FromBody] ChangePlanResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(
            new CreatePlanChangeCommand(
                subscriptionId, resource.NewPlanId),
            cancellationToken);

        return result.Fold<IActionResult>(
            upgrade => CreatedAtAction(
                nameof(GetPlanChangeById),
                new
                {
                    subscriptionId,
                    changeId = upgrade.Id
                },
                SubscriptionUpgradeResourceFromEntityAssembler.ToResourceFromEntity(upgrade)),
            MapSubscriptionError);
    }

    [HttpGet("{subscriptionId:int}/plan-changes")]
    [EndpointSummary("Get Plan Changes")]
    [EndpointDescription("Lists the plan changes of a subscription, newest first.")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionUpgradeResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlanChanges(
        [FromRoute] int subscriptionId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByIdQuery(subscriptionId),
            cancellationToken);

        if (subscription is null)
            return MapSubscriptionError(
                ESubscriptionError.SubscriptionNotFound);

        return Ok(subscription.Upgrades
            .OrderByDescending(u => u.ChangedAt)
            .Select(
                SubscriptionUpgradeResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{subscriptionId:int}/plan-changes/{changeId:int}")]
    [EndpointSummary("Get Plan Change by Id")]
    [ProducesResponseType(typeof(SubscriptionUpgradeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlanChangeById(
        [FromRoute] int subscriptionId,
        [FromRoute] int changeId,
        CancellationToken cancellationToken)
    {
        var subscription = await queryService.Handle(
            new GetSubscriptionByIdQuery(subscriptionId),
            cancellationToken);
        if (subscription is null)
            return MapSubscriptionError(
                ESubscriptionError.SubscriptionNotFound);
        var change = subscription.Upgrades
            .FirstOrDefault(u => u.Id == changeId);
        if (change is null)
            return MapSubscriptionError(
                ESubscriptionError.PlanChangeNotFound);
        return Ok(
            SubscriptionUpgradeResourceFromEntityAssembler.ToResourceFromEntity(change));
    }

    private IActionResult MapSubscriptionError(
        ESubscriptionError error)
    {
        var problem = SubscriptionErrorAssembler.ToProblemDetails(
            error,
            HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<SharedResource>>());

        return new ObjectResult(problem)
        {
            StatusCode = problem.Status,
            ContentTypes = { "application/problem+json" }
        };
    }
}