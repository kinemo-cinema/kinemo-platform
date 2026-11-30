namespace KinemoPlatform.API.Iam.Domain.Model.Commands;
public sealed record ChangeUserRoleCommand(int UserId, int ActorId, string Role);
