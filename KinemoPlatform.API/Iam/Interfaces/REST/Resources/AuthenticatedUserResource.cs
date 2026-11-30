namespace KinemoPlatform.API.Iam.Interfaces.REST.Resources;
public sealed record AuthenticatedUserResource(int Id, string Username, string Token, DateTime ExpiresAt, string Role);
