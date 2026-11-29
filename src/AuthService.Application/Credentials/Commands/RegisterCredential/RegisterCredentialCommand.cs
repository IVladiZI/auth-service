using AuthService.Application.Common.Mediator;
using AuthService.Domain.Common;

namespace AuthService.Application.Credentials.Commands.RegisterCredential;

public sealed class RegisterCredentialCommand(Guid userId, string password)
    : IRequest<Result<Guid, DomainError>>
{
    public Guid UserId { get; } = userId;
    public string Password { get; } = password;
}