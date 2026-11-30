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

public sealed class PasswordChangeTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AccountChangesOwnPasswordAndRevokesEveryExistingSession(bool manager)
    {
        const string previous = "Previous-password-2026!";
        const string replacement = "New-personal-password-2026!";
        var username = manager ? "gerente@gmail.com" : "personal-technician";
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        using var otherSession = factory.OpenClient();
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var account = new User(username, BCrypt.Net.BCrypt.HashPassword(previous));
            if (manager) account.ChangeRole("Manager");
            db.Add(account);
            await db.SaveChangesAsync();
        }
        async Task<string> SignIn(HttpClient browser, string password)
        {
            var response = await browser.PostAsJsonAsync("/api/v1/tokens", new { username, password });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<JsonObject>())!["token"]!.GetValue<string>();
        }
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignIn(client, previous));
        otherSession.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignIn(otherSession, previous));
        var path = "/api/v1/users/me/password";
        foreach (var request in new[] {
                     new { currentPassword = "incorrect", newPassword = replacement },
                     new { currentPassword = previous, newPassword = "short" },
                     new { currentPassword = previous, newPassword = previous },
                     new { currentPassword = previous, newPassword = new string('é', 40) } })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PatchAsJsonAsync(path, request)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/users/me")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,
            (await client.PatchAsJsonAsync(path, new { currentPassword = previous, newPassword = replacement })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/users/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await otherSession.GetAsync("/api/v1/users/me")).StatusCode);
        client.DefaultRequestHeaders.Authorization = null;
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync("/api/v1/tokens", new { username, password = previous })).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignIn(client, replacement));
        var profile = await client.GetFromJsonAsync<JsonObject>("/api/v1/users/me");
        Assert.Equal(manager ? "Manager" : "Technician", profile!["role"]!.GetValue<string>());
        using var check = factory.Services.CreateScope();
        var stored = await check.ServiceProvider.GetRequiredService<AppDbContext>().Set<User>().SingleAsync();
        Assert.NotEqual(replacement, stored.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(replacement, stored.PasswordHash));
    }

    [Fact]
    public async Task ChangingPasswordRequiresAnAuthenticatedSession()
    {
        using var factory = new CinemaApiFactory();
        using var client = factory.OpenClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PatchAsJsonAsync("/api/v1/users/me/password",
            new { currentPassword = "Any-password-2026!", newPassword = "Other-password-2026!" })).StatusCode);
    }
}
