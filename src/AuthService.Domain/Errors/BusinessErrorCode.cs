namespace AuthService.Domain.Errors;

public enum BusinessErrorCode
{
    InvalidUserId,
    InvalidEmail,
    InvalidPasswordHash,
    UserNotFound,
    UserInactive,
    UserServiceUnavailable,
    WeakPassword,
    CredentialAlreadyExists
}