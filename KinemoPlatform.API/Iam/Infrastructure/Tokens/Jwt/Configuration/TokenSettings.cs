namespace KinemoPlatform.API.Iam.Infrastructure.Tokens.Jwt.Configuration;

public sealed class TokenSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "kinemo-platform";
    public string Audience { get; set; } = "kinemo-platform-clients";
    public int ExpirationMinutes { get; set; } = 60;
}
