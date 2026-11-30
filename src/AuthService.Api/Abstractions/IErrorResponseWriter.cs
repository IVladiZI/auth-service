using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Abstractions;

public interface IErrorResponseWriter
{
    Task WriteAsync(HttpContext context, ProblemDetails problem);
}