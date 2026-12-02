using System.ComponentModel.DataAnnotations;

namespace KinemoPlatform.API.Subscriptions.Interfaces.REST.Resources;

public record CreateCinemaResource(
    [Required]
    [StringLength(150, MinimumLength = 1)]
    string Name);