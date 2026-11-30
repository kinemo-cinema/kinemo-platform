using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using KinemoPlatform.API.Iam.Application.CommandServices;
using KinemoPlatform.API.Iam.Application.QueryServices;
using KinemoPlatform.API.Iam.Application.Internal.CommandServices;
using KinemoPlatform.API.Iam.Application.Internal.QueryServices;
using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
using KinemoPlatform.API.Iam.Domain.Repositories;
using KinemoPlatform.API.Iam.Infrastructure.Hashing.BCrypt;
using KinemoPlatform.API.Iam.Infrastructure.Persistence.EFC.Repositories;
using KinemoPlatform.API.Iam.Infrastructure.Tokens.Jwt.Configuration;
using KinemoPlatform.API.Iam.Infrastructure.Tokens.Jwt.Services;
using KinemoPlatform.API.Resources;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;

namespace KinemoPlatform.API.Iam.Infrastructure.Authorization.Configuration;

public static class IamServiceCollectionExtensions
{
    public static IServiceCollection AddIam(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var settings = configuration.GetSection("Jwt").Get<TokenSettings>() ?? new TokenSettings();
        if (string.IsNullOrWhiteSpace(settings.Secret) && environment.IsDevelopment())
            settings.Secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        if (string.IsNullOrWhiteSpace(settings.Secret) || Encoding.UTF8.GetByteCount(settings.Secret) < 32)
            throw new InvalidOperationException("Set Jwt__Secret to a signing secret of at least 32 UTF-8 bytes.");
        if (settings.ExpirationMinutes is < 5 or > 1440 ||
            string.IsNullOrWhiteSpace(settings.Issuer) || string.IsNullOrWhiteSpace(settings.Audience))
            throw new InvalidOperationException("JWT requires an issuer, an audience and a lifetime of 5 to 1440 minutes.");

        services.AddSingleton(settings);
        services.AddSingleton<IHashingService, HashingService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenSessionRepository, TokenSessionRepository>();
        services.AddScoped<IUserCommandService, UserCommandService>();
        services.AddScoped<IUserQueryService, UserQueryService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthorizationHandler, CinemaAccessHandler>();
        services.AddAuthorization(options =>
        {
            options.AddPolicy("CinemaAccess", policy => policy.RequireAuthenticatedUser()
                .AddRequirements(new CinemaAccessRequirement()));
            options.AddPolicy("Manager", policy => policy.RequireRole("Manager"));
        });
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,
                ValidateAudience = true,
                ValidAudience = settings.Audience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero,
                NameClaimType = JwtRegisteredClaimNames.UniqueName,
                RoleClaimType = "role"
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var principal = context.Principal!;
                    var sessionId = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                    var subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                    var provider = context.HttpContext.RequestServices;
                    var user = int.TryParse(subject, out var parsedId)
                        ? await provider.GetRequiredService<IUserRepository>()
                            .FindByIdAsync(parsedId, context.HttpContext.RequestAborted) : null;
                    if (string.IsNullOrEmpty(sessionId) || !int.TryParse(subject, out var userId) ||
                        user is null ||
                        !await provider.GetRequiredService<ITokenService>()
                            .IsActiveAsync(sessionId, userId, context.HttpContext.RequestAborted))
                        context.Fail("The account or bearer session is no longer active.");
                    else if (principal.Identity is ClaimsIdentity identity)
                    {
                        foreach (var claim in identity.FindAll("role").ToArray()) identity.RemoveClaim(claim);
                        identity.AddClaim(new Claim("role", user.Role));
                    }
                },
                OnForbidden = async context =>
                {
                    var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status403Forbidden,
                        Title = localizer["IamAccessDenied"]
                    }, options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json",
                        cancellationToken: context.HttpContext.RequestAborted);
                },
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.Headers.WWWAuthenticate = "Bearer";
                    await context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status401Unauthorized,
                        Title = localizer["IamAuthenticationRequired"],
                        Detail = localizer["IamInvalidToken"]
                    }, options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json", cancellationToken: context.HttpContext.RequestAborted);
                }
            };
        });
        return services;
    }
}
