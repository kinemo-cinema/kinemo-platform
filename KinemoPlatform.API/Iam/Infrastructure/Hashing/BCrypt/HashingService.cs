using KinemoPlatform.API.Iam.Application.Internal.OutboundServices;
namespace KinemoPlatform.API.Iam.Infrastructure.Hashing.BCrypt;

public sealed class HashingService : IHashingService
{
    private static readonly string MissingUserHash = global::BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());

    public string Hash(string password) => global::BCrypt.Net.BCrypt.HashPassword(password);
    public bool Verify(string password, string? hash) => global::BCrypt.Net.BCrypt.Verify(password, hash ?? MissingUserHash);
}
