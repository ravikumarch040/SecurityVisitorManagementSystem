using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using VMS.Application.Common.Interfaces;
using VMS.Application.Features.Auth.Commands;
using VMS.Domain.Entities;

namespace VMS.UnitTests.Application.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        var store = new Mock<IUserStore<AppUser>>();
        _userManagerMock = new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        _tokenServiceMock = new Mock<ITokenService>();
        _handler = new LoginCommandHandler(_userManagerMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithInvalidEmail_ReturnsFailure()
    {
        _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var command = new LoginCommand("invalid@test.com", "password");
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Invalid");
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsAuthResponse()
    {
        var user = new AppUser
        {
            Id = "user-1",
            Email = "test@test.com",
            UserName = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            IsActive = true,
            TenantId = Guid.NewGuid()
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync("test@test.com")).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, "password")).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "TenantAdmin" });
        _tokenServiceMock.Setup(x => x.GenerateAccessTokenAsync(user)).ReturnsAsync("test-jwt-token");
        _tokenServiceMock.Setup(x => x.GenerateRefreshToken()).Returns("test-refresh-token");

        var command = new LoginCommand("test@test.com", "password");
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AccessToken.Should().Be("test-jwt-token");
        result.Value.Email.Should().Be("test@test.com");
        result.Value.Roles.Should().Contain("TenantAdmin");
    }

    [Fact]
    public async Task Handle_WithInactiveUser_ReturnsFailure()
    {
        var user = new AppUser { Email = "test@test.com", IsActive = false };
        _userManagerMock.Setup(x => x.FindByEmailAsync("test@test.com")).ReturnsAsync(user);

        var command = new LoginCommand("test@test.com", "password");
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
    }
}
