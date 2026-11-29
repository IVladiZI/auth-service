namespace AuthService.Infrastructure.Clients;

public sealed class UserManagementClientOptions
{
    public const string SectionName = "UserManagementClient";

    public string BaseUrl { get; set; } = "http://localhost:8080";
    public int ConnectTimeoutSeconds { get; set; } = 3;
    public int AttemptTimeoutSeconds { get; set; } = 3;
    public int TotalTimeoutSeconds { get; set; } = 12;
    public int RetryCount { get; set; } = 2;
    public int RetryDelayMilliseconds { get; set; } = 200;
    public double CircuitBreakerFailureRatio { get; set; } = 0.5;
    public int CircuitBreakerMinimumThroughput { get; set; } = 10;
    public int CircuitBreakerSamplingSeconds { get; set; } = 30;
    public int CircuitBreakerBreakSeconds { get; set; } = 15;
    public int PooledConnectionLifetimeMinutes { get; set; } = 5;
}