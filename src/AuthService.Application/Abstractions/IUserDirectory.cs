using AuthService.Application.Users;
using AuthService.Domain.Common;

namespace AuthService.Application.Abstractions;

public interface IUserDirectory
{
    Task<Result<UserSummary, DomainError>> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}