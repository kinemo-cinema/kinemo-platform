using System.IdentityModel.Tokens.Jwt;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.QueryServices;
using KinemoPlatform.API.Iam.Domain.Model.Queries;
using KinemoPlatform.API.Iam.Domain.Model.Commands;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;
using KinemoPlatform.API.Iam.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Controllers;
[ApiController]
[Route("api/v1/users")]
[Tags("Users")]
public sealed class UsersController(IUserCommandService commands, IUserQueryService queries) : ControllerBase
{
    [Authorize(Policy = "Manager")]
    [HttpGet]
    [EndpointSummary("List cinema accounts and their roles")]
    [ProducesResponseType<IEnumerable<UserResource>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) =>
        Ok((await queries.Handle(new GetUsersQuery(), cancellationToken))
            .Select(UserResourceFromEntityAssembler.ToResourceFromEntity));

    [Authorize(Policy = "Manager")]
    [HttpPatch("{userId:int}/role")]
    [EndpointSummary("Change another account's cinema role")]
    [ProducesResponseType<UserResource>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRole(int userId, ChangeUserRoleResource resource, CancellationToken cancellationToken)
    {
        var actorId = int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value,
            System.Globalization.CultureInfo.InvariantCulture);
        var result = await commands.Handle(new ChangeUserRoleCommand(userId, actorId, resource.Role), cancellationToken);
        return result.Fold<IActionResult>(user => Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => IamErrorAssembler.ToActionResult(error, this));
    }

    [AllowAnonymous]
    [HttpPost]
    [EndpointSummary("Register a user")]
    [ProducesResponseType<UserResource>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SignUp(SignUpResource resource, CancellationToken cancellationToken)
    {
        var result = await commands.Handle(
            SignUpCommandFromResourceAssembler.ToCommandFromResource(resource), cancellationToken);
        return result.Fold<IActionResult>(
            user => StatusCode(StatusCodes.Status201Created, UserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => IamErrorAssembler.ToActionResult(error, this));
    }

    [HttpGet("me")]
    [EndpointSummary("Get the authenticated user")]
    [ProducesResponseType<UserResource>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value,
            System.Globalization.CultureInfo.InvariantCulture);
        var user = await queries.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user is null ? Unauthorized() : Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user));
    }
}
