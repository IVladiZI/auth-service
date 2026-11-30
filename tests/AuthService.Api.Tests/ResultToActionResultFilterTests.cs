using AuthService.Api.Attributes;
using AuthService.Api.Filters;
using AuthService.Domain.Common;
using AuthService.Domain.Errors;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System.Text.Json;

namespace AuthService.Api.Tests;

public class ResultToActionResultFilterTests
{
    private static ResultExecutingContext CreateContext(object value, bool createdOnSuccess = false)
    {
        var descriptor = new ActionDescriptor
        {
            EndpointMetadata = createdOnSuccess
                ? new List<object> { new CreatedOnSuccessAttribute() }
                : new List<object>()
        };

        var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), descriptor);

        return new ResultExecutingContext(
            actionContext, new List<IFilterMetadata>(), new ObjectResult(value), new object());
    }

    private static Task Run(ResultExecutingContext context) =>
        new ResultToActionResultFilter().OnResultExecutionAsync(
            context, () => Task.FromResult<ResultExecutedContext>(null!));

    [Fact]
    public async Task Success_Without_Attribute_Should_Return_200()
    {
        var id = Guid.NewGuid();
        var context = CreateContext(Result<Guid, DomainError>.Ok(id));

        await Run(context);

        var ok = context.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(id);
    }

    [Fact]
    public async Task Success_With_CreatedOnSuccess_Should_Return_201()
    {
        var context = CreateContext(Result<Guid, DomainError>.Ok(Guid.NewGuid()), createdOnSuccess: true);

        await Run(context);

        context.Result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status201Created);
    }

    [Theory]
    [InlineData(BusinessErrorCode.InvalidUserId, 400)]
    [InlineData(BusinessErrorCode.WeakPassword, 400)]
    [InlineData(BusinessErrorCode.UserNotFound, 404)]
    [InlineData(BusinessErrorCode.CredentialAlreadyExists, 409)]
    [InlineData(BusinessErrorCode.UserInactive, 422)]
    [InlineData(BusinessErrorCode.UserServiceUnavailable, 503)]
    public async Task Failure_Should_Map_Each_Code_To_Its_Http_Status(BusinessErrorCode code, int expectedStatus)
    {
        var context = CreateContext(Result<Guid, DomainError>.Fail(new DomainError(code, "detail")));

        await Run(context);

        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(expectedStatus);
        result.Value.Should().BeOfType<ProblemDetails>().Which.Status.Should().Be(expectedStatus);
    }

    [Fact]
    public async Task Failure_5xx_Should_Not_Expose_Internal_Detail()
    {
        var error = new DomainError(BusinessErrorCode.UserServiceUnavailable, "HttpRequestException");
        var context = CreateContext(Result<Guid, DomainError>.Fail(error));

        await Run(context);

        var problem = context.Result.Should().BeOfType<ObjectResult>().Subject.Value;
        JsonSerializer.Serialize(problem).Should().NotContain("HttpRequestException");
    }

    [Fact]
    public async Task Failure_4xx_Should_Include_The_Error_Code()
    {
        var error = new DomainError(BusinessErrorCode.WeakPassword, "min-length-8");
        var context = CreateContext(Result<Guid, DomainError>.Fail(error));

        await Run(context);

        var problem = context.Result.Should().BeOfType<ObjectResult>().Subject.Value;
        JsonSerializer.Serialize(problem).Should().Contain("WeakPassword");
    }

    [Fact]
    public async Task Value_That_Is_Not_A_Result_Should_Pass_Through_Unchanged()
    {
        var context = CreateContext("hola");
        var original = context.Result;

        await Run(context);

        context.Result.Should().BeSameAs(original);
    }
}