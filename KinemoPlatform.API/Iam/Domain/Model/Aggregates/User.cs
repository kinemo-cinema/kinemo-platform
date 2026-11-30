using System.Text.Json.Serialization;
using KinemoPlatform.API.Iam.Domain.Model.ValueObjects;
using KinemoPlatform.API.Shared.Domain.Model;
using KinemoPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace KinemoPlatform.API.Iam.Domain.Model.Aggregates;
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
    public string Role { get; private set; } = UserRoles.Technician;
    [JsonIgnore] public string PasswordHash { get; private set; } = string.Empty;
    [JsonIgnore] public string? PasswordSetupHash { get; private set; }
    [JsonIgnore] public DateTime? PasswordSetupExpiresAt { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public static string Normalize(string username) => username.Trim().ToUpperInvariant();

    public void ChangeRole(string role)
    {
        if (!UserRoles.IsValid(role)) throw new ArgumentOutOfRangeException(nameof(role));
        if (role == UserRoles.Manager && NormalizedUsername != "GERENTE@GMAIL.COM")
            throw new InvalidOperationException("The manager account is reserved.");
        Role = role;
    }

    public void PreparePasswordSetup(string hash, DateTime expiresAt)
    {
        PasswordSetupHash = hash;
        PasswordSetupExpiresAt = expiresAt;
    }
}
