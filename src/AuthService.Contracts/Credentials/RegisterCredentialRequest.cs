namespace AuthService.Contracts.Credentials;
public sealed class RegisterCredentialRequest
{
    public Guid UserId { get; init; }
    public string Password { get; init; } = string.Empty;
}