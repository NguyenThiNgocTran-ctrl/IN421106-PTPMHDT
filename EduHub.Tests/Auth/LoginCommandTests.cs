using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        // TODO 6.1: Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("StrongPass123", account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, _clock);

        // Act
        var result = await handler.HandleAsync(new LoginCommand(account.Email, "StrongPass123"));

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        // TODO 6.2
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), account.PasswordHash)).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, _clock);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new LoginCommand(account.Email, "WrongPass")));

        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        // TODO 6.3
        var hasher = new Argon2PasswordHasher();
        var hash1 = hasher.Hash("MySecret@2026");
        var hash2 = hasher.Hash("MySecret@2026");

        Assert.True(hasher.Verify("MySecret@2026", hash1));
        Assert.False(hasher.Verify("WrongSecret", hash1));
        Assert.NotEqual(hash1, hash2); // salt ngẫu nhiên mỗi lần băm
    }
}