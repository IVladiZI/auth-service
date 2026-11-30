using AuthService.Api.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.ProblemHandling;

public sealed class ErrorResponseWriter : IErrorResponseWriter
{
    public Task WriteAsync(HttpContext context, ProblemDetails problem)
    {
        context.Response.Clear();
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        return context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json");
    }
}