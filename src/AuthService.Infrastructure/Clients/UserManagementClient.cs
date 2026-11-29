using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AuthService.Application.Abstractions;
using AuthService.Application.Users;
using AuthService.Domain.Common;
using AuthService.Domain.Errors;
using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace AuthService.Infrastructure.Clients;

public sealed class UserManagementClient(
    HttpClient httpClient,
    ILogger<UserManagementClient> logger) : IUserDirectory
{
    // DTO privado: solo los campos que Auth necesita. System.Text.Json ignora el resto.
    private sealed record UserResponseDto(Guid Id, string Email, string Status);

    public async Task<Result<UserSummary, DomainError>> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync($"api/users/{userId}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Failure(BusinessErrorCode.UserNotFound, userId.ToString());
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "UserManagement respondió {StatusCode} al consultar un usuario",
                    (int)response.StatusCode);
                return Failure(BusinessErrorCode.UserServiceUnavailable, ((int)response.StatusCode).ToString());
            }

            var dto = await response.Content.ReadFromJsonAsync<UserResponseDto>(cancellationToken);
            if (dto is null)
            {
                return Failure(BusinessErrorCode.UserServiceUnavailable, "empty-body");
            }

            return Result<UserSummary, DomainError>.Ok(new UserSummary(dto.Id, dto.Email, dto.Status));
        }
        catch (Exception ex) when (IsTransient(ex, cancellationToken))
        {
            logger.LogWarning(ex, "No se pudo consultar UserManagement: {ErrorType}", ex.GetType().Name);
            return Failure(BusinessErrorCode.UserServiceUnavailable, ex.GetType().Name);
        }
    }

    // Si el llamador cancela, la excepción se propaga. Solo se traducen los fallos del servicio remoto.
    private static bool IsTransient(Exception ex, CancellationToken cancellationToken) =>
        ex switch
        {
            HttpRequestException => true,
            TimeoutRejectedException => true,
            BrokenCircuitException => true,
            JsonException => true,
            TaskCanceledException => !cancellationToken.IsCancellationRequested,
            _ => false
        };

    private static Result<UserSummary, DomainError> Failure(BusinessErrorCode code, string detail) =>
        Result<UserSummary, DomainError>.Fail(new DomainError(code, detail));
}
