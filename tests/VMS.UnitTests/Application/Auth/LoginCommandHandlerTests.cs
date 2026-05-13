using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using VMS.Application.Common.Interfaces;
using VMS.Application.Features.Auth.Commands;
using VMS.Domain.Entities;
using VMS.Infrastructure.Persistence;

namespace VMS.UnitTests.Application.Auth;

public class LoginCommandHandlerTests
{
    private static (LoginCommandHandler Handler, AppDbContext Db) CreateHandler(Mock<UserManager<AppUser>> userManager, Mock<ITokenService> tokenService)
    {
        var tenantContextMock = new Mock<ITenantContext>();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options, tenantContextMock.Object);
        db.Database.EnsureCreated();
        var handler = new LoginCommandHandler(userManager.Object, tokenService.Object, db);
        return (handler, db);
    }

    [Fact]
    public async Task Handle_WithInvalidEmail_ReturnsFailure()
    {
        var store = new Mock<IUserStore<AppUser>>();
        var userManager = new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        var tokenService = new Mock<ITokenService>();

        userManager.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var (handler, db) = CreateHandler(userManager, tokenService);
        await using (db)
        {
            var command = new LoginCommand("invalid@test.com", "password");
            var result = await handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Contain("Invalid");
        }
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsAuthResponse()
    {
        var store = new Mock<IUserStore<AppUser>>();
        var userManager = new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        var tokenService = new Mock<ITokenService>();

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

        userManager.Setup(x => x.FindByEmailAsync("test@test.com")).ReturnsAsync(user);
        userManager.Setup(x => x.CheckPasswordAsync(user, "password")).ReturnsAsync(true);
        userManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "TenantAdmin" });
        tokenService.Setup(x => x.GenerateAccessTokenAsync(user)).ReturnsAsync("test-jwt-token");
        tokenService.Setup(x => x.GenerateRefreshToken()).Returns("test-refresh-token");

        var (handler, db) = CreateHandler(userManager, tokenService);
        await using (db)
        {
            var command = new LoginCommand("test@test.com", "password");
            var result = await handler.Handle(command, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value!.AccessToken.Should().Be("test-jwt-token");
            result.Value.Email.Should().Be("test@test.com");
            result.Value.Roles.Should().Contain("TenantAdmin");
            db.RefreshTokens.Should().HaveCount(1);
        }
    }

    [Fact]
    public async Task Handle_WithInactiveUser_ReturnsFailure()
    {
        var store = new Mock<IUserStore<AppUser>>();
        var userManager = new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        var tokenService = new Mock<ITokenService>();

        var user = new AppUser { Email = "test@test.com", IsActive = false };
        userManager.Setup(x => x.FindByEmailAsync("test@test.com")).ReturnsAsync(user);

        var (handler, db) = CreateHandler(userManager, tokenService);
        await using (db)
        {
            var command = new LoginCommand("test@test.com", "password");
            var result = await handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
        }
    }
}
