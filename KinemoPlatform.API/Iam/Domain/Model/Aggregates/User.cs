using System.Text.Json.Serialization;
using KinemoPlatform.API.Shared.Domain.Model;
using KinemoPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace KinemoPlatform.API.Iam.Domain.Model.Aggregates;

/// <summary>Account aggregate with a normalized unique username and an audited password hash.</summary>
public sealed class User : AggregateRoot, IAuditableEntity
{
    private User() { }

    public User(string username, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        Username = username.Trim();
        NormalizedUsername = Normalize(username);
        PasswordHash = passwordHash;
    }

    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string NormalizedUsername { get; private set; } = string.Empty;
    [JsonIgnore] public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public static string Normalize(string username) => username.Trim().ToUpperInvariant();
}
