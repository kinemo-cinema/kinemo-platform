namespace KinemoPlatform.API.Iam.Domain.Model.ValueObjects;

public static class UserRoles
{
    public const string Manager = "Manager";
    public const string Technician = "Technician";
    public static bool IsValid(string role) => role is Manager or Technician;
}
