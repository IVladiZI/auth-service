using AuthService.Domain.Credentials;
using AuthService.Domain.Errors;
using FluentAssertions;

namespace AuthService.Domain.Tests;

public class PasswordPolicyTests
{
    [Fact]
    public void Validate_Should_Return_Null_When_Password_Is_Valid()
    {
        PasswordPolicy.Validate("Str0ng-Passw0rd").Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1234567")]
    public void Validate_Should_Fail_When_Password_Is_Empty_Or_Too_Short(string? password)
    {
        var error = PasswordPolicy.Validate(password);

        error.Should().NotBeNull();
        error!.Code.Should().Be(BusinessErrorCode.WeakPassword);
    }

    [Fact]
    public void Validate_Should_Fail_When_Password_Is_Too_Long()
    {
        var error = PasswordPolicy.Validate(new string('a', PasswordPolicy.MaxLength + 1));

        error.Should().NotBeNull();
        error!.Code.Should().Be(BusinessErrorCode.WeakPassword);
    }

    [Fact]
    public void Validate_Should_Accept_Password_At_Exact_Limits()
    {
        PasswordPolicy.Validate(new string('a', PasswordPolicy.MinLength)).Should().BeNull();
        PasswordPolicy.Validate(new string('a', PasswordPolicy.MaxLength)).Should().BeNull();
    }
}