using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Abstractions;

public interface IExceptionToProblemDetailsMapper
{
    ProblemDetails Map(HttpContext context, Exception exception);
}