using System.Text.RegularExpressions;
using AuthService.Domain.Common;
using AuthService.Domain.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace AuthService.Api.ProblemHandling;

public static class ProblemDetailsBuilder
{
    private static readonly Regex PlaceholderRegex = new(@"\{\d+\}", RegexOptions.Compiled);
    private static readonly Regex DoubleSpaceRegex = new(@"\s{2,}", RegexOptions.Compiled);

    // Qué código de negocio se traduce a qué estado HTTP. Lo que no esté aquí es un 500.
    public static int StatusFor(BusinessErrorCode code) => code switch
    {
        BusinessErrorCode.InvalidUserId => StatusCodes.Status400BadRequest,
        BusinessErrorCode.WeakPassword => StatusCodes.Status400BadRequest,
        BusinessErrorCode.UserNotFound => StatusCodes.Status404NotFound,
        BusinessErrorCode.CredentialAlreadyExists => StatusCodes.Status409Conflict,
        BusinessErrorCode.UserInactive => StatusCodes.Status422UnprocessableEntity,
        BusinessErrorCode.UserServiceUnavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError
    };

    public static ProblemDetails FromDomainError(DomainError error, HttpContext context)
    {
        var status = StatusFor(error.Code);

        // En 5xx el detalle puede traer datos internos (por ejemplo el nombre de una excepción).
        var detail = status < StatusCodes.Status500InternalServerError ? error.Detail : null;
        var message = FormatMessage(error.Code, detail);

        var problem = Create(context, status, message);
        problem.Extensions["errors"] = new[] { new { code = error.Code.ToString(), message, detail } };
        return problem;
    }

    public static ProblemDetails Create(HttpContext context, int status, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = ReasonPhrases.GetReasonPhrase(status),
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        return problem;
    }

    private static string FormatMessage(BusinessErrorCode code, string? detail)
    {
        var template = BusinessErrorMessages.Messages.TryGetValue(code, out var found)
            ? found
            : code.ToString();

        if (!string.IsNullOrWhiteSpace(detail))
        {
            try
            {
                return string.Format(template, detail);
            }
            catch (FormatException)
            {
                return $"{template} {detail}";
            }
        }

        var cleaned = PlaceholderRegex.Replace(template, string.Empty);
        return DoubleSpaceRegex.Replace(cleaned, " ").Trim();
    }
}