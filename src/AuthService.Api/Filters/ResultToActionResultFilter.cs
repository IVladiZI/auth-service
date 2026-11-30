using AuthService.Api.Attributes;
using AuthService.Api.ProblemHandling;
using AuthService.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthService.Api.Filters;

public sealed class ResultToActionResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var returned = context.Result switch
        {
            ObjectResult objectResult => objectResult.Value,
            JsonResult jsonResult => jsonResult.Value,
            _ => null
        };

        var type = returned?.GetType();
        if (returned is null || !type!.IsGenericType || type.GetGenericTypeDefinition() != typeof(Result<,>))
        {
            await next();
            return;
        }

        var isSuccess = (bool)type.GetProperty("IsSuccess")!.GetValue(returned)!;

        if (!isSuccess)
        {
            var error = type.GetProperty("Error")!.GetValue(returned);

            var problem = error is DomainError domainError
                ? ProblemDetailsBuilder.FromDomainError(domainError, context.HttpContext)
                : ProblemDetailsBuilder.Create(
                    context.HttpContext,
                    StatusCodes.Status500InternalServerError,
                    "Ocurrió un error inesperado.");

            var failure = new ObjectResult(problem) { StatusCode = problem.Status };
            failure.ContentTypes.Add("application/problem+json");
            context.Result = failure;

            await next();
            return;
        }

        var value = type.GetProperty("Value")!.GetValue(returned);

        var createdOnSuccess = context.ActionDescriptor.EndpointMetadata
            .OfType<CreatedOnSuccessAttribute>()
            .Any();

        context.Result = createdOnSuccess
            ? new ObjectResult(new { Id = value }) { StatusCode = StatusCodes.Status201Created }
            : new OkObjectResult(value);

        await next();
    }
}