using System.IdentityModel.Tokens.Jwt;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Interfaces.REST.Resources;
using KinemoPlatform.API.Iam.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Controllers;

/// <summary>Issues bearer tokens and revokes the current session.</summary>
[ApiController]
[Route("api/v1/tokens")]
[Tags("Tokens")]
public sealed class TokensController(IUserCommandService commands, ITokenService tokens) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    [EndpointSummary("Sign in and issue a bearer token")]
    [ProducesResponseType<AuthenticatedUserResource>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SignIn(SignInResource resource, CancellationToken cancellationToken)
    {
        var result = await commands.Handle(
            SignInCommandFromResourceAssembler.ToCommandFromResource(resource), cancellationToken);
        return result.Fold<IActionResult>(
            user => Ok(AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => IamErrorAssembler.ToActionResult(error, this));
    }

    [HttpDelete("current")]
    [EndpointSummary("Sign out and revoke the current bearer token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SignOut(CancellationToken cancellationToken)
    {
        await tokens.RevokeAsync(User.FindFirst(JwtRegisteredClaimNames.Jti)!.Value, cancellationToken);
        return NoContent();
    }
}
