using AuthService.Application.Abstractions;
using AuthService.Application.Common.Mediator;
using AuthService.Domain.Common;
using AuthService.Domain.Credentials;
using AuthService.Domain.Entities;
using AuthService.Domain.Errors;
using AuthService.Domain.Repositories;

namespace AuthService.Application.Credentials.Commands.RegisterCredential;

public sealed class RegisterCredentialCommandHandler(
    IUserDirectory userDirectory,
    ICredentialRepository credentialRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterCredentialCommand, Result<Guid, DomainError>>
{
    public async Task<Result<Guid, DomainError>> Handle(
        RegisterCredentialCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Política de contraseña (barato, no toca red ni BD)
        var policyError = PasswordPolicy.Validate(request.Password);
        if (policyError is not null)
            return Result<Guid, DomainError>.Fail(policyError);

        // 2. Ya tiene credenciales (consulta local, antes de llamar a otro servicio)
        if (await credentialRepository.ExistsByUserIdAsync(request.UserId, cancellationToken))
            return Result<Guid, DomainError>.Fail(
                new DomainError(BusinessErrorCode.CredentialAlreadyExists, request.UserId.ToString()));

        // 3. El usuario existe en UserManagement y está activo
        var userResult = await userDirectory.GetByIdAsync(request.UserId, cancellationToken);
        if (!userResult.IsSuccess)
            return Result<Guid, DomainError>.Fail(userResult.Error!);

        var user = userResult.Value!;
        if (!user.IsActive)
            return Result<Guid, DomainError>.Fail(
                new DomainError(BusinessErrorCode.UserInactive, user.Id.ToString()));

        // 4. Hash: la contraseña en claro no pasa de aquí
        var passwordHash = passwordHasher.Hash(request.Password);

        // 5. Entidad de dominio
        var credentialResult = Credential.TryCreate(user.Id, user.Email, passwordHash);
        if (!credentialResult.IsSuccess)
            return Result<Guid, DomainError>.Fail(credentialResult.Error!);

        var credential = credentialResult.Value!;

        // 6. Persistir
        await credentialRepository.AddAsync(credential, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid, DomainError>.Ok(credential.Id);
    }
}