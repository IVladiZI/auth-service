using AuthService.Domain.Errors;

namespace AuthService.Domain.Common;

public sealed record DomainError(BusinessErrorCode Code, string? Detail);