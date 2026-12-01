using System.ComponentModel.DataAnnotations;

namespace KinemoPlatform.API.Iam.Interfaces.REST.Resources;

public sealed record SignUpResource(
    [Required(ErrorMessage = "IamUsernameRequired")]
    [EmailAddress]
    [StringLength(100)]
    string Username,

    [Required(ErrorMessage = "IamPasswordRequired")]
    [StringLength(72, MinimumLength = 10)]
    string Password);