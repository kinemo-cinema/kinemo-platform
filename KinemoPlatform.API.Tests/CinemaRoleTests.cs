using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KinemoPlatform.API.Tests;

public sealed class CinemaRoleTests
{
    private const string Password = "Cinema-role-tests-2026!";

    private static async Task<JsonObject> Body(HttpResponseMessage response) =>
        (await JsonNode.ParseAsync(
            await response.Content.ReadAsStreamAsync()))!.AsObject();

    private static async Task<(int Id, string Token)> Account(
        CinemaApiFactory factory,
        HttpClient client,
        string username,
        bool manager)
    {
        if (manager)
        {
            using var scope = factory.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var seeded = new User(
                username,
                BCrypt.Net.BCrypt.HashPassword(Password));

            seeded.ChangeRole("Manager");

            db.Add(seeded);
            await db.SaveChangesAsync();

            var login = await client.PostAsJsonAsync(
                "/api/v1/tokens",
                new
                {
                    username = seeded.Username,
                    password = Password
                });

            Assert.Equal(HttpStatusCode.OK, login.StatusCode);

            return (
                seeded.Id,
                (await Body(login))["token"]!.GetValue<string>());
        }

        var registered = await client.PostAsJsonAsync(
            "/api/v1/users",
            new
            {
                username,
                password = Password,
                role = "Manager"
            });

        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);

        var user = await Body(registered);

        Assert.Equal("Technician", user["role"]!.GetValue<string>());

        var response = await client.PostAsJsonAsync(
            "/api/v1/tokens",
            new
            {
                username,
                password = Password
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return (
            user["id"]!.GetValue<int>(),
            (await Body(response))["token"]!.GetValue<string>());
    }

    [Fact]
    public async Task TechnicianCannotChangeCommercialResourcesOrPermissionsIncludingLegacyRoutes()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();

        var account = await Account(
            factory,
            client,
            "technician@cinema.com",
            false);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", account.Token);

        foreach (var path in new[]
                 {
                     "/api/v1/movies",
                     "/api/v1/rooms",
                     "/api/v1/shows",
                     "/api/v1/ticketing-integrations",
                     "/api/v1/ticketing/integrations",
                     "/api/v1/analytics/reports",
                     "/api/v1/subscriptions"
                 })
        {
            Assert.Equal(
                HttpStatusCode.Forbidden,
                (await client.PostAsJsonAsync(path, new { })).StatusCode);
        }

        foreach (var path in new[]
                 {
                     "/api/v1/users",
                     "/api/v1/subscriptions",
                     "/api/v1/analytics/dashboards/latest",
                     "/api/v1/ticketing-integrations"
                 })
        {
            Assert.Equal(
                HttpStatusCode.Forbidden,
                (await client.GetAsync(path)).StatusCode);
        }

        Assert.Equal(
            HttpStatusCode.NotFound,
            (await client.PatchAsJsonAsync(
                $"/api/v1/users/{account.Id}/role",
                new { role = "Manager" })).StatusCode);

        foreach (var path in new[]
                 {
                     "/api/v1/users/me",
                     "/api/v1/movies",
                     "/api/v1/shows",
                     "/api/v1/rooms",
                     "/api/v1/executions",
                     "/api/v1/equipment",
                     "/api/v1/incidents",
                     "/api/v1/equipment-tests",
                     "/api/v1/maintenance-orders"
                 })
        {
            Assert.Equal(
                HttpStatusCode.OK,
                (await client.GetAsync(path)).StatusCode);
        }
    }

    [Fact]
    public async Task ReservedManagerChoosesEmailAndPasswordOnce()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();

        const string email = "manager@cinema.com";
        const string code =
            "1234567890abcdef1234567890abcdef1234567890abcdef1234567890abcdef";

        Assert.Equal(
            HttpStatusCode.Conflict,
            (await client.PostAsJsonAsync(
                "/api/v1/users",
                new
                {
                    username = "gerente@gmail.com",
                    password = Password
                })).StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var manager = new User("gerente@gmail.com", "pending");

            manager.ChangeRole("Manager");

            manager.PreparePasswordSetup(
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(code))),
                DateTime.UtcNow.AddHours(1));

            db.Add(manager);
            await db.SaveChangesAsync();
        }

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync(
                "/api/v1/tokens",
                new
                {
                    username = "gerente@gmail.com",
                    password = Password
                })).StatusCode);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync(
                "/api/v1/users/manager-password",
                new
                {
                    code = new string('a', 64),
                    username = email,
                    password = Password
                })).StatusCode);

        Assert.Equal(
            HttpStatusCode.NoContent,
            (await client.PostAsJsonAsync(
                "/api/v1/users/manager-password",
                new
                {
                    code,
                    username = email,
                    password = Password
                })).StatusCode);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync(
                "/api/v1/users/manager-password",
                new
                {
                    code,
                    username = email,
                    password = "Another-password-2026!"
                })).StatusCode);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync(
                "/api/v1/tokens",
                new
                {
                    username = "gerente@gmail.com",
                    password = Password
                })).StatusCode);

        var login = await client.PostAsJsonAsync(
            "/api/v1/tokens",
            new
            {
                username = email,
                password = Password
            });

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var account = await Body(login);

        Assert.Equal("Manager", account["role"]!.GetValue<string>());

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                account["token"]!.GetValue<string>());

        Assert.Equal(
            HttpStatusCode.OK,
            (await client.GetAsync("/api/v1/users")).StatusCode);

        Assert.Equal(
            HttpStatusCode.NotFound,
            (await client.PatchAsJsonAsync(
                "/api/v1/users/1/role",
                new { role = "Manager" })).StatusCode);
    }

    [Fact]
    public async Task DatabaseCannotContainTwoManagers()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();

        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var firstManager = new User(
            "manager1@cinema.com",
            BCrypt.Net.BCrypt.HashPassword(Password));

        firstManager.ChangeRole("Manager");

        db.Add(firstManager);
        await db.SaveChangesAsync();

        var secondManager = new User(
            "manager2@cinema.com",
            BCrypt.Net.BCrypt.HashPassword(Password));

        secondManager.ChangeRole("Manager");

        db.Add(secondManager);

        await Assert.ThrowsAsync<DbUpdateException>(
            async () => await db.SaveChangesAsync());
    }

    [Fact]
    public async Task TechnicianRegistrationRequiresValidAndUniqueEmail()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();

        Assert.Equal(
            HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync(
                "/api/v1/users",
                new
                {
                    username = "invalid-email",
                    password = Password
                })).StatusCode);

        var registered = await client.PostAsJsonAsync(
            "/api/v1/users",
            new
            {
                username = "technician@cinema.com",
                password = Password,
                role = "Manager"
            });

        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);

        var account = await Body(registered);

        Assert.Equal("Technician", account["role"]!.GetValue<string>());

        Assert.Equal(
            HttpStatusCode.Conflict,
            (await client.PostAsJsonAsync(
                "/api/v1/users",
                new
                {
                    username = "TECHNICIAN@CINEMA.COM",
                    password = Password
                })).StatusCode);
    }
}