using AuthService.Domain.Entities;

namespace AuthService.Domain.Repositories;

public interface ICredentialRepository
{
    Task<bool> ExistsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Credential credential, CancellationToken cancellationToken = default);
}