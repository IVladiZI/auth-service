using AuthService.Domain.Common;
using AuthService.Domain.Errors;

namespace AuthService.Domain.Entities;

public class Credential
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Constructor sin parámetros para EF Core
    private Credential() { }

    private Credential(Guid userId, string email, string passwordHash)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = null;
    }

    public static Result<Credential, DomainError> TryCreate(
        Guid userId, string email, string passwordHash)
    {
        if (userId == Guid.Empty)
            return Result<Credential, DomainError>.Fail(
                new DomainError(BusinessErrorCode.InvalidUserId, nameof(userId)));

        if (string.IsNullOrWhiteSpace(email))
            return Result<Credential, DomainError>.Fail(
                new DomainError(BusinessErrorCode.InvalidEmail, nameof(email)));

        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result<Credential, DomainError>.Fail(
                new DomainError(BusinessErrorCode.InvalidPasswordHash, nameof(passwordHash)));

        return Result<Credential, DomainError>.Ok(
            new Credential(userId, NormalizeEmail(email), passwordHash));
    }

    // Pública y estática: el login normaliza el email con la misma regla
    public static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}