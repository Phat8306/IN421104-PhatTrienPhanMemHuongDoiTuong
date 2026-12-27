using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;
using IPasswordHasher = EduHub.Application.Auth.IPasswordHasher;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, default)).ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("StrongPass1!", account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        // Act
        var result = await handler.HandleAsync(new LoginCommand(account.Email, "StrongPass1!"));

        // Assert
        Assert.Equal("jwt-token", result.AccessToken);
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal(3600, result.ExpiresIn);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, default)).ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("WrongPass", account.PasswordHash)).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        // Act
        var act = () => handler.HandleAsync(new LoginCommand(account.Email, "WrongPass"));

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        // Arrange
        var hasher = new Argon2PasswordHasher();
        const string password = "MySecretPassword123!";

        // Act
        var hash1 = hasher.Hash(password);
        var hash2 = hasher.Hash(password);
        var valid = hasher.Verify(password, hash1);
        var invalid = hasher.Verify("WrongPassword!", hash1);
        var malformed = hasher.Verify(password, "abc");

        // Assert
        Assert.NotEqual(hash1, hash2);
        Assert.True(valid);
        Assert.False(invalid);
        Assert.False(malformed);
    }
}
