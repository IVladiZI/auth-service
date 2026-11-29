using AuthService.Application.Abstractions;

namespace AuthService.Infrastructure.Security;

public sealed class BcryptPasswordHasher(int workFactor) : IPasswordHasher
{
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.EnhancedHashPassword(password, workFactor);

    public bool Verify(string password, string hash) =>
        BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
}