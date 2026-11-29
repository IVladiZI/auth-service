namespace AuthService.Application.Users;

public sealed record UserSummary(Guid Id, string Email, string Status)
{
    public bool IsActive =>
        string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);
}