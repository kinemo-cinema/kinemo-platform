using System.ComponentModel.DataAnnotations;
namespace KinemoPlatform.API.Iam.Interfaces.REST.Resources;
public sealed record ChangeUserRoleResource([Required, RegularExpression("^(Manager|Technician)$")] string Role);
