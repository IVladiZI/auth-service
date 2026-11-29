using AuthService.Infrastructure.Security;
using FluentAssertions;
using Xunit;

namespace AuthService.Infrastructure.Tests;

public class BcryptPasswordHasherTests
{
    // Factor 4 es el mínimo de bcrypt: hace los tests rápidos. En producción se usa 12.
    private readonly BcryptPasswordHasher _hasher = new(workFactor: 4);

    [Fact]
    public void Hash_Should_Not_Return_The_Plain_Password()
    {
        var hash = _hasher.Hash("Str0ng-Passw0rd");

        hash.Should().NotBeNullOrWhiteSpace();
        hash.Should().NotContain("Str0ng-Passw0rd");
    }

    [Fact]
    public void Hash_Should_Produce_Different_Hashes_For_The_Same_Password()
    {
        // Cada hash lleva una sal aleatoria distinta
        _hasher.Hash("Str0ng-Passw0rd").Should().NotBe(_hasher.Hash("Str0ng-Passw0rd"));
    }

    [Fact]
    public void Verify_Should_Return_True_For_The_Correct_Password()
    {
        var hash = _hasher.Hash("Str0ng-Passw0rd");

        _hasher.Verify("Str0ng-Passw0rd", hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_Should_Return_False_For_A_Wrong_Password()
    {
        var hash = _hasher.Hash("Str0ng-Passw0rd");

        _hasher.Verify("otra-password-123", hash).Should().BeFalse();
    }

    [Fact]
    public void Verify_Should_Distinguish_Passwords_That_Differ_After_72_Bytes()
    {
        // bcrypt puro ignora todo lo posterior a 72 bytes. El modo Enhanced no.
        var prefix = new string('a', 80);
        var hash = _hasher.Hash(prefix + "X");

        _hasher.Verify(prefix + "X", hash).Should().BeTrue();
        _hasher.Verify(prefix + "Y", hash).Should().BeFalse();
    }
}