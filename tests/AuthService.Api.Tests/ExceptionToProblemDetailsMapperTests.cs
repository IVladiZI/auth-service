using AuthService.Api.ProblemHandling;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AuthService.Api.Tests;

public class ExceptionToProblemDetailsMapperTests
{
    private readonly ExceptionToProblemDetailsMapper _mapper = new();
    private readonly DefaultHttpContext _context = new();

    [Fact]
    public void Unique_Violation_Should_Map_To_409()
    {
        var inner = new PostgresException(
            "duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation);

        var problem = _mapper.Map(_context, new DbUpdateException("fallo", inner));

        problem.Status.Should().Be(StatusCodes.Status409Conflict);
    }

    [Fact]
    public void Other_DbUpdateException_Should_Map_To_500()
    {
        var problem = _mapper.Map(_context, new DbUpdateException("otro fallo"));

        problem.Status.Should().Be(StatusCodes.Status500InternalServerError);
    }

    [Fact]
    public void TimeoutException_Should_Map_To_504()
    {
        var problem = _mapper.Map(_context, new TimeoutException());

        problem.Status.Should().Be(StatusCodes.Status504GatewayTimeout);
    }

    [Fact]
    public void Unexpected_Exception_Should_Not_Leak_Its_Message()
    {
        var problem = _mapper.Map(_context, new InvalidOperationException("clave-secreta-123"));

        problem.Status.Should().Be(StatusCodes.Status500InternalServerError);
        problem.Detail.Should().NotContain("clave-secreta-123");
    }
}