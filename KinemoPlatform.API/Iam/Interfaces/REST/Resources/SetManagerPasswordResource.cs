using System.ComponentModel.DataAnnotations;
namespace KinemoPlatform.API.Iam.Interfaces.REST.Resources;
public sealed record SetManagerPasswordResource(
    [Required, StringLength(64, MinimumLength = 64)] string Code,
    [Required, StringLength(72, MinimumLength = 10)] string Password);
