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
        (await JsonNode.ParseAsync(await response.Content.ReadAsStreamAsync()))!.AsObject();

    private static async Task<(int Id, string Token)> Account(CinemaApiFactory factory, HttpClient client, string username, bool manager)
    {
        var registered = await client.PostAsJsonAsync("/api/v1/users", new { username, password = Password, role = "Manager" });
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        var user = await Body(registered);
        Assert.Equal("Technician", user["role"]!.GetValue<string>());
        if (manager)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            (await db.Set<User>().SingleAsync(u => u.Username == username)).ChangeRole("Manager");
            await db.SaveChangesAsync();
        }
        var response = await client.PostAsJsonAsync("/api/v1/tokens", new { username, password = Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (user["id"]!.GetValue<int>(), (await Body(response))["token"]!.GetValue<string>());
    }

    [Fact]
    public async Task TechnicianCannotChangeCommercialResourcesOrPermissionsIncludingLegacyRoutes()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var account = await Account(factory, client, "technician", false);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.Token);
        foreach (var path in new[] { "/api/v1/movies", "/api/v1/rooms", "/api/v1/shows",
                     "/api/v1/ticketing-integrations", "/api/v1/ticketing/integrations",
                     "/api/v1/analytics/reports", "/api/v1/subscriptions" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(path, new { })).StatusCode);
        foreach (var path in new[] { "/api/v1/users", "/api/v1/subscriptions", "/api/v1/analytics/dashboards/latest",
                     "/api/v1/ticketing-integrations" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PatchAsJsonAsync($"/api/v1/users/{account.Id}/role", new { role = "Manager" })).StatusCode);
        foreach (var path in new[] { "/api/v1/users/me", "/api/v1/movies", "/api/v1/shows", "/api/v1/rooms",
                     "/api/v1/executions", "/api/v1/equipment", "/api/v1/incidents", "/api/v1/equipment-tests",
                     "/api/v1/maintenance-orders" })
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task ManagerChangesRolesAndExistingSessionsImmediatelyUseDatabasePermissions()
    {
        using var factory = new CinemaApiFactory();
        using var managerClient = factory.OpenClient();
        using var technicianClient = factory.OpenClient();
        var manager = await Account(factory, managerClient, "manager", true);
        var technician = await Account(factory, technicianClient, "technician", false);
        managerClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", manager.Token);
        technicianClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", technician.Token);
        Assert.Equal(HttpStatusCode.OK, (await managerClient.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,
            (await managerClient.PatchAsJsonAsync($"/api/v1/users/{manager.Id}/role", new { role = "Technician" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await managerClient.PatchAsJsonAsync($"/api/v1/users/{technician.Id}/role", new { role = "Administrator" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await managerClient.PatchAsJsonAsync($"/api/v1/users/{technician.Id}/role", new { role = "Manager" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await technicianClient.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await managerClient.PatchAsJsonAsync($"/api/v1/users/{technician.Id}/role", new { role = "Technician" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await technicianClient.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal("Technician", (await Body(await technicianClient.GetAsync("/api/v1/users/me")))["role"]!.GetValue<string>());
    }
}
