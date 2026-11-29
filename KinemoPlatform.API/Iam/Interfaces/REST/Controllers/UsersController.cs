using System.IdentityModel.Tokens.Jwt;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.QueryServices;
using KinemoPlatform.API.Iam.Domain.Model.Queries;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;
using KinemoPlatform.API.Iam.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Controllers;

/// <summary>Registers accounts and exposes the authenticated user's public profile.</summary>
[ApiController]
[Route("api/v1/users")]
[Tags("Users")]
public sealed class UsersController(IUserCommandService commands, IUserQueryService queries) : ControllerBase
{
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
