using AuthService.Domain.Common;
using AuthService.Domain.Errors;

namespace AuthService.Domain.Credentials;

public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int MaxLength = 128;

    // Devuelve null si la contraseña cumple la política.
    public static DomainError? Validate(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return new DomainError(BusinessErrorCode.WeakPassword, "required");

        if (password.Length < MinLength)
            return new DomainError(BusinessErrorCode.WeakPassword, $"min-length-{MinLength}");

        if (password.Length > MaxLength)
            return new DomainError(BusinessErrorCode.WeakPassword, $"max-length-{MaxLength}");

        return null;
    }
}