using System.ComponentModel.DataAnnotations;
namespace KinemoPlatform.API.Iam.Interfaces.REST.Resources;
public sealed record ChangePasswordResource(
    [Required, StringLength(72)] string CurrentPassword,
    [Required, StringLength(72, MinimumLength = 10)] string NewPassword);
