namespace KinemoPlatform.API.Iam.Domain.Model.Entities;

/// <summary>Persists the lifetime and revocation of one bearer token.</summary>
public sealed class TokenSession
{
    private TokenSession() { }

    public TokenSession(string id, int userId, DateTime expiresAt)
    {
        Id = id;
        UserId = userId;
        ExpiresAt = expiresAt;
    }

    public string Id { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public void Revoke() => RevokedAt ??= DateTime.UtcNow;
}
