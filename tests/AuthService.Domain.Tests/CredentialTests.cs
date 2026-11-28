using AuthService.Domain.Entities;
using AuthService.Domain.Errors;
using FluentAssertions;

namespace AuthService.Domain.Tests;

public class CredentialTests
{
    private const string ValidHash = "hash-de-prueba";

    [Fact]
    public void TryCreate_Should_Succeed_With_Valid_Data()
    {
        var userId = Guid.NewGuid();

        var result = Credential.TryCreate(userId, "user@example.com", ValidHash);

        result.IsSuccess.Should().BeTrue();
        result.Value!.UserId.Should().Be(userId);
        result.Value.Id.Should().NotBe(Guid.Empty);
        result.Value.PasswordHash.Should().Be(ValidHash);
        result.Value.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void TryCreate_Should_Normalize_Email()
    {
        var result = Credential.TryCreate(Guid.NewGuid(), "  User@Example.COM ", ValidHash);

        result.Value!.Email.Should().Be("user@example.com");
    }

    [Fact]
    public void TryCreate_Should_Set_CreatedAt_In_Utc()
    {
        var result = Credential.TryCreate(Guid.NewGuid(), "user@example.com", ValidHash);

        result.Value!.CreatedAt.Offset.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void TryCreate_Should_Fail_When_UserId_Is_Empty()
    {
        var result = Credential.TryCreate(Guid.Empty, "user@example.com", ValidHash);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be(BusinessErrorCode.InvalidUserId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TryCreate_Should_Fail_When_Email_Is_Blank(string email)
    {
        var result = Credential.TryCreate(Guid.NewGuid(), email, ValidHash);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be(BusinessErrorCode.InvalidEmail);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TryCreate_Should_Fail_When_Hash_Is_Blank(string hash)
    {
        var result = Credential.TryCreate(Guid.NewGuid(), "user@example.com", hash);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be(BusinessErrorCode.InvalidPasswordHash);
    }
}