using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;
using IPasswordHasher = EduHub.Application.Auth.IPasswordHasher;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler Login, RefreshCommandHandler Refresh, InMemoryRefreshTokenStore Store, ManualClock Clock, Account Account)
        CreateSut()
    {
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, default)).ReturnsAsync(account);
        accounts.Setup(a => a.FindByIdAsync(account.Id, default)).ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

        var login = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var refresh = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);
        return (login, refresh, store, clock, account);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        // Arrange
        var (login, refresh, store, _, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass1!"));
        var oldHash = RefreshTokens.Hash(initial.RefreshToken);

        // Act
        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        // Assert
        Assert.NotEqual(initial.RefreshToken, rotated.RefreshToken);
        var oldStored = await store.FindByHashAsync(oldHash);
        Assert.NotNull(oldStored);
        Assert.True(oldStored.IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        // Arrange
        var (login, refresh, _, _, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass1!"));
        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        // Act
        var reuseOld = () => refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(reuseOld);
        var useRotated = () => refresh.HandleAsync(new RefreshCommand(rotated.RefreshToken));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(useRotated);
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        // Arrange
        var (login, refresh, _, clock, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass1!"));
        clock.Advance(TimeSpan.FromDays(8));

        // Act
        var act = () => refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
    }
}
