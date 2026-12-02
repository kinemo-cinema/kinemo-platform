using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace KinemoPlatform.API.Tests;

public sealed class IamAndRoutesTests
{
    private const string Password = "Cinema-password-2026!";

    private static async Task<JsonObject> Body(HttpResponseMessage response) =>
        (await JsonNode.ParseAsync(await response.Content.ReadAsStreamAsync()))!.AsObject();

    private static async Task<(string Username, string Token)> RegisterAndSignIn(HttpClient client, CinemaApiFactory factory, bool manager = true)
    {
        var username = manager ? "gerente@gmail.com" : $"operator-{Guid.NewGuid():N}@cinema.com";
        if (manager)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = new User(username, BCrypt.Net.BCrypt.HashPassword(Password));
            user.ChangeRole("Manager");
            db.Add(user);
            await db.SaveChangesAsync();
        }
        else Assert.Equal(HttpStatusCode.Created,
            (await client.PostAsJsonAsync("/api/v1/users", new { username, password = Password })).StatusCode);
        var signedIn = await client.PostAsJsonAsync("/api/v1/tokens", new { username, password = Password });
        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        return (username, (await Body(signedIn))["token"]!.GetValue<string>());
    }

    [Fact]
    public async Task OpenApiDocumentsCanonicalResourcesAcrossAllContextsWithUniqueOperationIds()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var spec = await Body(response);
        Assert.Equal("/", spec["servers"]![0]!["url"]!.GetValue<string>());
        var paths = spec["paths"]!.AsObject();
        foreach (var resource in new[] { "movies", "shows", "rooms", "ticketing-integrations",
                     "executions", "equipment", "subscriptions", "subscription-plans", "users", "tokens" })
            Assert.True(paths.ContainsKey("/api/v1/" + resource), resource);
        Assert.Contains(paths, p => p.Key.Contains("/seat-allocation"));
        Assert.Contains(paths, p => p.Key.Contains("/analytics/dashboards"));
        Assert.DoesNotContain(paths, p => p.Key.Contains("history", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(paths, p => p.Key.EndsWith("/search") || p.Key.EndsWith("/preparation"));
        var methods = new HashSet<string> { "get", "post", "patch", "put", "delete" };
        var operations = paths.SelectMany(p => p.Value!.AsObject())
            .Where(p => methods.Contains(p.Key)).Select(p => p.Value!.AsObject()).ToArray();
        var ids = operations.Select(o => o["operationId"]!.GetValue<string>()).ToArray();
        Assert.Equal(ids.Length, ids.Distinct().Count());
        Assert.True(paths["/api/v1/users"]!["post"]!["security"] is null or JsonArray { Count: 0 });
        Assert.True(paths["/api/v1/tokens"]!["post"]!["security"] is null or JsonArray { Count: 0 });
        Assert.NotEmpty(paths["/api/v1/movies"]!["get"]!["security"]!.AsArray());
    }

    [Theory]
    [InlineData("/api/v1/movies")]
    [InlineData("/api/v1/shows")]
    [InlineData("/api/v1/rooms")]
    [InlineData("/api/v1/ticketing-integrations")]
    [InlineData("/api/v1/shows/1/seat-allocation")]
    [InlineData("/api/v1/executions")]
    [InlineData("/api/v1/equipment")]
    [InlineData("/api/v1/analytics/dashboards/latest")]
    [InlineData("/api/v1/subscriptions")]
    public async Task EveryContextRequiresABearerToken(string path)
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task RegistrationPersistsHashesAndRejectsNormalizedDuplicatesAndInvalidPasswords()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var account = await RegisterAndSignIn(client, factory, false);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Set<User>().SingleAsync(u => u.NormalizedUsername == User.Normalize(account.Username));
        Assert.NotEqual(Password, user.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash));
        Assert.NotNull(user.CreatedAt);
        var duplicate = await client.PostAsJsonAsync("/api/v1/users",
            new { username = account.Username.ToUpperInvariant(), password = Password });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        var invalid = await client.PostAsJsonAsync("/api/v1/users",
            new { username = "other@cinema.com", password = new string('\u00E9', 40) });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var blank = await client.PostAsJsonAsync("/api/v1/users", new { username = " ", password = Password });
        Assert.Equal(HttpStatusCode.BadRequest, blank.StatusCode);
        var index = db.Model.FindEntityType(typeof(User))!.GetIndexes();
        Assert.Contains(index, i => i.IsUnique && i.Properties.Any(p => p.Name == nameof(User.NormalizedUsername)));
    }

    [Fact]
    public async Task AuthenticationLocalizesFailuresAndRevokesOnlyTheCurrentSession()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var first = await RegisterAndSignIn(client, factory);
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/tokens")
        {
            Content = JsonContent.Create(new { username = first.Username, password = "incorrect" })
        };
        request.Headers.AcceptLanguage.ParseAdd("es-PE");
        var incorrect = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Unauthorized, incorrect.StatusCode);
        Assert.Contains("incorrectos", (await Body(incorrect))["detail"]!.GetValue<string>());
        var second = await client.PostAsJsonAsync("/api/v1/tokens",
            new { username = first.Username, password = Password });
        var secondToken = (await Body(second))["token"]!.GetValue<string>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", first.Token);
        var me = await client.GetAsync("/api/v1/users/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await Body(me);
        Assert.Equal(first.Username, user["username"]!.GetValue<string>());
        Assert.False(user.ContainsKey("passwordHash"));
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/v1/tokens/current")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/users/me")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secondToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/users/me")).StatusCode);
    }

    [Fact]
    public async Task RejectsAlteredExpiredAndWrongAudienceTokens()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var account = await RegisterAndSignIn(client, factory);
        var original = new JwtSecurityTokenHandler().ReadJwtToken(account.Token);
        foreach (var token in new[] { account.Token + "broken", CreateToken(true), CreateToken(false) })
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/users/me")).StatusCode);
        }

        string CreateToken(bool expired)
        {
            var now = DateTime.UtcNow;
            return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                "kinemo-platform", expired ? "kinemo-platform-clients" : "another-client", original.Claims,
                notBefore: now.AddMinutes(-10), expires: expired ? now.AddMinutes(-1) : now.AddMinutes(10),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    CinemaApiFactory.SigningSecret)), SecurityAlgorithms.HmacSha256)));
        }
    }

    [Fact]
    public async Task AuthenticatedUserCanReachTheConnectedContextServices()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var account = await RegisterAndSignIn(client, factory);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.Token);
        foreach (var path in new[] { "/api/v1/movies", "/api/v1/shows", "/api/v1/rooms",
                     "/api/v1/ticketing-integrations", "/api/v1/executions",
                     "/api/v1/equipment", "/api/v1/subscriptions", "/api/v1/subscription-plans" })
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
    }
    [Fact]
    public async Task MovieRoomShowAndSeatAllocationUseTheExistingContextFacades()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        var account = await RegisterAndSignIn(client, factory);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.Token);

        var movieResponse = await client.PostAsJsonAsync("/api/v1/movies",
            new { title = "Integration movie", durationMinutes = 90, genre = "Action" });
        Assert.Equal(HttpStatusCode.Created, movieResponse.StatusCode);
        var movie = await Body(movieResponse);
        var movieId = movie["id"]!.GetValue<int>();
        var roomResponse = await client.PostAsJsonAsync("/api/v1/rooms", new { name = "Room A", capacity = 12 });
        Assert.Equal(HttpStatusCode.Created, roomResponse.StatusCode);
        var roomId = (await Body(roomResponse))["id"]!.GetValue<int>();
        var start = DateTimeOffset.UtcNow.AddDays(1);
        var showResponse = await client.PostAsJsonAsync("/api/v1/shows",
            new { movieId, roomId, startDateTime = start, endDateTime = start.AddMinutes(90) });
        Assert.Equal(HttpStatusCode.Created, showResponse.StatusCode);
        var showId = (await Body(showResponse))["id"]!.GetValue<int>();

        var seatsPath = $"/api/v1/shows/{showId}/seat-allocation";
        var seats = await client.PostAsync(seatsPath, null);
        Assert.Equal(HttpStatusCode.Created, seats.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(seatsPath + "/seats")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync(seatsPath, null)).StatusCode);

        var overlap = await client.PostAsJsonAsync("/api/v1/shows",
            new { movieId, roomId, startDateTime = start, endDateTime = start.AddMinutes(90) });
        Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync($"/api/v1/rooms/{roomId}/inspections",
            new { observations = "Room inspected for integration test" })).StatusCode);
        var equipment = await client.PostAsJsonAsync("/api/v1/equipment",
            new { roomId, name = "Motion equipment", equipmentType = 0, usefulLifeHours = 1000 });
        Assert.Equal(HttpStatusCode.Created, equipment.StatusCode);
        var equipmentId = (await Body(equipment))["id"]!.GetValue<int>();
        var incident = await client.PostAsJsonAsync("/api/v1/incidents",
            new { equipmentId, description = "Maintenance integration incident", severity = 0 });
        Assert.Equal(HttpStatusCode.Created, incident.StatusCode);
        var incidentId = (await Body(incident))["id"]!.GetValue<int>();
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/v1/equipment-tests",
            new { equipmentId, channel = 0 })).StatusCode);
        var order = await client.PostAsJsonAsync("/api/v1/maintenance-orders",
            new { equipmentId, incidentId, type = 1, scheduledDate = start });
        Assert.Equal(HttpStatusCode.Created, order.StatusCode);
        var orderId = (await Body(order))["id"]!.GetValue<int>();
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/v1/maintenance-orders/{orderId}/completion",
            new { notes = "Maintenance completed" })).StatusCode);

        using (var sensoryScope = factory.Services.CreateScope())
        {
            var db = sensoryScope.ServiceProvider.GetRequiredService<AppDbContext>();

            var testMovie = await db.Set<KinemoPlatform.API.Movies.Domain.Model.Aggregates.Movie>()
                .Include(m => m.SensoryContent)
                .ThenInclude(s => s.Tracks)
                .SingleAsync(m => m.Id == movieId);

            Assert.True(testMovie.AssociateSensoryFile(
                KinemoPlatform.API.Movies.Domain.Model.ValueObjects.EEffectType.Motion,
                "test-motion.json",
                5400));

            await db.SaveChangesAsync();
        }
        var sensory = await Body(await client.GetAsync($"/api/v1/movies/{movieId}/sensory-content"));
        var execution = await client.PostAsJsonAsync("/api/v1/executions",
            new { showId, sensoryContentId = sensory["id"]!.GetValue<int>() });
        Assert.True(execution.StatusCode == HttpStatusCode.Created, await execution.Content.ReadAsStringAsync());
        var executionId = (await Body(execution))["id"]!.GetValue<int>();
        foreach (var status in new[] { "Paused", "InProgress", "Finished" })
            Assert.Equal(HttpStatusCode.OK, (await client.PatchAsJsonAsync($"/api/v1/executions/{executionId}",
                new { status })).StatusCode);

        var integration = await client.PostAsJsonAsync("/api/v1/ticketing-integrations",
            new { cinemaId = 1, providerName = "Unconfigured provider" });
        Assert.Equal(HttpStatusCode.Created, integration.StatusCode);
        var integrationId = (await Body(integration))["id"]!.GetValue<int>();
        var sync = await client.PostAsJsonAsync($"/api/v1/ticketing-integrations/{integrationId}/syncs", new { showId });
        Assert.Equal(HttpStatusCode.Created, sync.StatusCode);
        Assert.Equal("Failed", (await Body(sync))["status"]!.GetValue<string>());

        var dashboard = await client.PostAsJsonAsync("/api/v1/analytics/dashboards",
            new { periodStart = start.AddHours(-1), periodEnd = start.AddHours(3) });
        Assert.Equal(HttpStatusCode.Created, dashboard.StatusCode);
        var metrics = (await Body(dashboard))["metrics"]!.AsArray();
        Assert.Contains(metrics, metric => metric!["metricType"]!.GetValue<string>() == "ShowCount" &&
            metric["metricValue"]!.GetValue<decimal>() == 1m);
    }

    [Fact]
public async Task DuplicateActiveSubscriptionsReturnConflictWithTheIntegratedCorrection()
{
    using var factory = new CinemaApiFactory();
    using var client = factory.OpenClient();

    var account = await RegisterAndSignIn(client, factory);

    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", account.Token);

    int planId;
    int cinemaId;

    using (var scope = factory.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cinema =
            new KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Cinema(
                "Kinemo Test Cinema");

        var plan =
            new KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.SubscriptionPlan(
                KinemoPlatform.API.Subscriptions.Domain.Model.ValueObjects.EPlanType.Starter,
                "Test plan", 25m, 2);

        db.Add(cinema);
        db.Add(plan);

        await db.SaveChangesAsync();

        cinemaId = cinema.Id;
        planId = plan.Id;
    }

    var invalidCinema = await client.PostAsJsonAsync(
        "/api/v1/subscriptions",
        new { cinemaId = int.MaxValue, planId });

    Assert.Equal(HttpStatusCode.NotFound, invalidCinema.StatusCode);

    var request = new { cinemaId, planId };

    var created = await client.PostAsJsonAsync(
        "/api/v1/subscriptions", request);

    Assert.Equal(HttpStatusCode.Created, created.StatusCode);

    var duplicate = await client.PostAsJsonAsync(
        "/api/v1/subscriptions", request);

    Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

    var subscriptionId = (await Body(created))["id"]!.GetValue<int>();

    var filtered = await client.GetFromJsonAsync<JsonArray>(
        $"/api/v1/subscriptions?cinemaId={cinemaId}&status=Active");

    Assert.Single(filtered!);

    Assert.Equal(
        "Kinemo Test Cinema",
        filtered![0]!["cinemaName"]!.GetValue<string>());

    int secondPlanId;

    using (var scope = factory.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var plan =
            new KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.SubscriptionPlan(
                KinemoPlatform.API.Subscriptions.Domain.Model.ValueObjects.EPlanType.Growth,
                "Growth plan", 50m, 4);

        db.Add(plan);

        await db.SaveChangesAsync();

        secondPlanId = plan.Id;
    }

    var change = await client.PostAsJsonAsync(
        $"/api/v1/subscriptions/{subscriptionId}/plan-changes",
        new { newPlanId = secondPlanId });

    Assert.Equal(HttpStatusCode.Created, change.StatusCode);

    Assert.Equal(
        secondPlanId,
        (await Body(change))["newPlanId"]!.GetValue<int>());

    Assert.Equal(
        HttpStatusCode.OK,
        (await client.GetAsync(change.Headers.Location)).StatusCode);

    Assert.Single(
        (await client.GetFromJsonAsync<JsonArray>(
            $"/api/v1/subscriptions/{subscriptionId}/plan-changes"))!);

    Assert.Equal(
        HttpStatusCode.ServiceUnavailable,
        (await client.PostAsJsonAsync(
            $"/api/v1/subscriptions/{subscriptionId}/payments",
            new
            {
                amount = 50m,
                paymentToken = "test-provider-not-configured"
            })).StatusCode);

    Assert.Empty(
        (await client.GetFromJsonAsync<JsonArray>(
            $"/api/v1/subscriptions/{subscriptionId}/payments"))!);

    using var check = factory.Services.CreateScope();

    Assert.Equal(
        1,
        await check.ServiceProvider.GetRequiredService<AppDbContext>()
            .Set<KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Subscription>()
            .CountAsync());
    }
}




