using AuthService.Api.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AuthService.Api.ProblemHandling;

public sealed class ExceptionToProblemDetailsMapper : IExceptionToProblemDetailsMapper
{
    public ProblemDetails Map(HttpContext context, Exception exception) => exception switch
    {
        // Índice único violado: dos peticiones simultáneas intentaron registrar lo mismo.
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
            ProblemDetailsBuilder.Create(context, StatusCodes.Status409Conflict,
                "Ya existe un registro con esos datos."),

        TimeoutException =>
            ProblemDetailsBuilder.Create(context, StatusCodes.Status504GatewayTimeout,
                "El servicio de base de datos no respondió a tiempo."),

        NpgsqlException =>
            ProblemDetailsBuilder.Create(context, StatusCodes.Status502BadGateway,
                "No fue posible conectar con PostgreSQL."),

        // Nunca se devuelve el mensaje de la excepción: puede contener datos internos.
        _ => ProblemDetailsBuilder.Create(context, StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado.")
    };
}