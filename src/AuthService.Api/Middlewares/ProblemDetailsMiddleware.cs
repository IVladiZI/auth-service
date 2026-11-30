using AuthService.Api.Abstractions;

namespace AuthService.Api.Middlewares;

public sealed class ProblemDetailsMiddleware(
    IExceptionToProblemDetailsMapper mapper,
    IErrorResponseWriter writer,
    ILogger<ProblemDetailsMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión: no hay a quién responder.
            logger.LogInformation(
                "Petición cancelada por el cliente: {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var problem = mapper.Map(context, ex);

            if (problem.Status >= StatusCodes.Status500InternalServerError)
                logger.LogError(ex, "Error no controlado en {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            else
                logger.LogWarning(ex, "Petición rechazada en {Method} {Path}",
                    context.Request.Method, context.Request.Path);

            await writer.WriteAsync(context, problem);
        }
    }
}