namespace KinemoPlatform.API.Iam.Domain.Model.Commands;
public sealed record ChangePasswordCommand(int UserId, string CurrentPassword, string NewPassword);
