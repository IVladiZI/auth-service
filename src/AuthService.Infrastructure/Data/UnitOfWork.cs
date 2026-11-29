using AuthService.Domain.Repositories;

namespace AuthService.Infrastructure.Data;

public sealed class UnitOfWork(AuthDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}