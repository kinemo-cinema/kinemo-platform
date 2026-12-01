namespace KinemoPlatform.API.Iam.Domain.Model.Commands;

public sealed record SetManagerPasswordCommand(
    string Code,
    string Username,
    string Password);