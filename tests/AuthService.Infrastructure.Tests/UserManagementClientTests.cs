using AuthService.Domain.Errors;
using AuthService.Infrastructure.Clients;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;
using System.Text;

namespace AuthService.Infrastructure.Tests;

public class UserManagementClientTests
{
    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }

    private static UserManagementClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        new(
            new HttpClient(new StubHandler(respond)) { BaseAddress = new Uri("http://localhost/") },
            NullLogger<UserManagementClient>.Instance);

    private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task GetByIdAsync_Should_Return_UserSummary_When_Response_Is_200()
    {
        var id = Guid.NewGuid();
        var client = CreateClient(_ => Json(HttpStatusCode.OK,
            $$"""{"id":"{{id}}","email":"a@b.com","status":"Active","documentNumber":"123"}"""));

        var result = await client.GetByIdAsync(id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.Email.Should().Be("a@b.com");
        result.Value.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_UserNotFound_When_Response_Is_404()
    {
        var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var result = await client.GetByIdAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be(BusinessErrorCode.UserNotFound);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_ServiceUnavailable_When_Response_Is_500()
    {
        var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var result = await client.GetByIdAsync(Guid.NewGuid());

        result.Error!.Code.Should().Be(BusinessErrorCode.UserServiceUnavailable);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_ServiceUnavailable_When_Body_Is_Invalid()
    {
        var client = CreateClient(_ => Json(HttpStatusCode.OK, "esto no es json"));

        var result = await client.GetByIdAsync(Guid.NewGuid());

        result.Error!.Code.Should().Be(BusinessErrorCode.UserServiceUnavailable);
    }

    [Theory]
    [MemberData(nameof(TransientExceptions))]
    public async Task GetByIdAsync_Should_Return_ServiceUnavailable_On_Transient_Failures(Exception ex)
    {
        var client = CreateClient(_ => throw ex);

        var result = await client.GetByIdAsync(Guid.NewGuid());

        result.Error!.Code.Should().Be(BusinessErrorCode.UserServiceUnavailable);
    }

    public static IEnumerable<object[]> TransientExceptions()
    {
        yield return new object[] { new HttpRequestException("conexión rechazada") };
        yield return new object[] { new TimeoutRejectedException("timeout") };
        yield return new object[] { new BrokenCircuitException("circuito abierto") };
    }

    [Fact]
    public async Task GetByIdAsync_Should_Propagate_Cancellation_Requested_By_Caller()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var client = CreateClient(_ => Json(HttpStatusCode.OK, "{}"));

        var act = () => client.GetByIdAsync(Guid.NewGuid(), cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}