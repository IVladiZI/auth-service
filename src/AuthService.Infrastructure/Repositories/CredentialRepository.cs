using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public sealed class CredentialRepository(AuthDbContext context) : ICredentialRepository
{
    public Task<bool> ExistsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        context.Credentials
            .AsNoTracking()
            .AnyAsync(c => c.UserId == userId, cancellationToken);

    public async Task AddAsync(Credential credential, CancellationToken cancellationToken = default)
    {
        await context.Credentials.AddAsync(credential, cancellationToken);
    }
}