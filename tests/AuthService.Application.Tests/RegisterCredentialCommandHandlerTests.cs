using AuthService.Application.Abstractions;
using AuthService.Application.Credentials.Commands.RegisterCredential;
using AuthService.Application.Users;
using AuthService.Domain.Common;
using AuthService.Domain.Entities;
using AuthService.Domain.Errors;
using AuthService.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace AuthService.Application.Tests;

public class RegisterCredentialCommandHandlerTests
{
    private const string ValidPassword = "Str0ng-Passw0rd";

    private readonly Mock<IUserDirectory> _directory = new();
    private readonly Mock<ICredentialRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly RegisterCredentialCommandHandler _handler;

    public RegisterCredentialCommandHandlerTests()
    {
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("HASHED");
        _handler = new RegisterCredentialCommandHandler(
            _directory.Object, _repository.Object, _hasher.Object, _unitOfWork.Object);
    }

    private void GivenUser(Guid id, string status = "Active") =>
        _directory
            .Setup(d => d.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<UserSummary, DomainError>.Ok(
                new UserSummary(id, "User@Example.com", status)));

    private void GivenDirectoryFails(Guid id, BusinessErrorCode code) =>
        _directory
            .Setup(d => d.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<UserSummary, DomainError>.Fail(new DomainError(code, "detail")));

    [Fact]
    public async Task Handle_Should_Register_Credential_When_Data_Is_Valid()
    {
        var userId = Guid.NewGuid();
        GivenUser(userId);

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repository.Verify(r => r.AddAsync(
            It.Is<Credential>(c =>
                c.UserId == userId &&
                c.PasswordHash == "HASHED" &&
                c.Email == "user@example.com"),
            It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Never_Store_The_Plain_Password()
    {
        var userId = Guid.NewGuid();
        GivenUser(userId);
        Credential? saved = null;
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Credential>(), It.IsAny<CancellationToken>()))
            .Callback<Credential, CancellationToken>((c, _) => saved = c);

        await _handler.Handle(new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        saved.Should().NotBeNull();
        saved!.PasswordHash.Should().NotContain(ValidPassword);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    public async Task Handle_Should_Fail_And_Skip_Remote_Call_When_Password_Is_Weak(string password)
    {
        var userId = Guid.NewGuid();

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, password), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be(BusinessErrorCode.WeakPassword);
        _directory.Verify(d => d.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _hasher.Verify(h => h.Hash(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_And_Skip_Remote_Call_When_Credential_Already_Exists()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(r => r.ExistsByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        result.Error!.Code.Should().Be(BusinessErrorCode.CredentialAlreadyExists);
        _directory.Verify(d => d.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_User_Does_Not_Exist()
    {
        var userId = Guid.NewGuid();
        GivenDirectoryFails(userId, BusinessErrorCode.UserNotFound);

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        result.Error!.Code.Should().Be(BusinessErrorCode.UserNotFound);
        _repository.Verify(r => r.AddAsync(It.IsAny<Credential>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_User_Is_Inactive()
    {
        var userId = Guid.NewGuid();
        GivenUser(userId, status: "Inactive");

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        result.Error!.Code.Should().Be(BusinessErrorCode.UserInactive);
        _repository.Verify(r => r.AddAsync(It.IsAny<Credential>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_UserManagement_Is_Unavailable()
    {
        var userId = Guid.NewGuid();
        GivenDirectoryFails(userId, BusinessErrorCode.UserServiceUnavailable);

        var result = await _handler.Handle(
            new RegisterCredentialCommand(userId, ValidPassword), CancellationToken.None);

        result.Error!.Code.Should().Be(BusinessErrorCode.UserServiceUnavailable);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}